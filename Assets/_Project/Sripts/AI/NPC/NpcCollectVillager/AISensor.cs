using UnityEngine;
using System.Collections.Generic;
using System;
using System.Collections;

//[ExecuteInEditMode]
public class AISensor : MonoBehaviour
{
    [Header("Общая настройка наблюдения")]
    public float distance = 10f;
    public float angle = 30f;
    public float height = 1.0f;
    public Color meshColor = Color.red;
    public int scanFrequency = 30;
    public LayerMask layers;
    public LayerMask occlusionLayers;
    public List<GameObject> Objects = new List<GameObject>();

    Collider[] colliders = new Collider[50];
    private Mesh mesh;
    private int count;
    private float scanInterval;
    float scanTimer;
    
    public bool isScanning {get; set;}
    public Action EnemyVision;
    public Action<Transform> EnemyPos;
    private Coroutine _coroutineTimerVisibleEnemy;

    [Header("Время подтверждения цели")]
    public GameObject tempObject;//{ get; private set;}
    private bool _targetVis;
    public float _timeVis = 3f;// "3" до скольки длится проверка
    public float waitMoment { get; set; } //вообще можно float сделать и постепенно проверять через ienumerator
    private float timeIEnum = 0.25f; //время для настройки инумератора

    void Start()
    {
        scanInterval = 1.0f / scanFrequency; // пока интервал в секунду
        isScanning = true;
    }

    void Update() //раз в 1 сек проверка на сканирование
    {
        if (isScanning)
        {
            scanTimer -= Time.deltaTime;
            if (scanTimer < 0)
            {
                scanTimer += scanInterval;
                Scan();
            }
        }
    }
    private void Scan()
    {
        count = Physics.OverlapSphereNonAlloc(transform.position, distance, colliders, layers, QueryTriggerInteraction.Collide);
        //Objects.Clear();
        // for (int i = 0; i < count; ++i)
        // {
            tempObject = colliders[0].gameObject;
            if (tempObject != null && IsInSight(tempObject))
            {
                Objects.Add(tempObject);
                EnemyVision.Invoke();
            }
            else
            {
                tempObject = null;
            }
        //}
    }
    public void OnCoroutineVisibleEnemy()
    {
        //_coroutineTimerVisibleEnemy = StartCoroutine(_timerVisibleEnemy());
    }
    public void OffCoroutineVisibleEnemy()
    {
        //StopCoroutine(_coroutineTimerVisibleEnemy);
        //StopAllCoroutines();
    }
    // private IEnumerator _timerVisibleEnemy()
    // {
    //     waitMoment = 0;
    //     while (true)
    //     {
    //         Debug.Log(waitMoment);
    //         count = Physics.OverlapSphereNonAlloc(transform.position, distance, colliders, layers);// Если нет цели - ищем
    //         if (count >= 0)
    //             tempObject = colliders[0].gameObject; // Первый попавшийся
    //         else
    //             tempObject = null;
    //         
    //         // Проверяем видимость текущей цели
    //         if (tempObject != null && IsInSight(tempObject))
    //         {
    //             waitMoment += timeIEnum;
    //             EnemyPos.Invoke(tempObject.transform); //Обновление позиции
    //         }
    //         else
    //         {
    //             waitMoment = 0;
    //             tempObject = null;
    //         }
    //         yield return new WaitForSeconds(timeIEnum);
    //     }
    // }
    public bool IsInSight(GameObject obj)
    {
        Vector3 origin = transform.position;
        Vector3 dest = obj.transform.position;
        Vector3 direction = dest - origin;
        if (direction.y < 0 || direction.y > height)
        {
            return false;
        }

        direction.y = 0;
        float deltaAngle = Vector3.Angle(direction, transform.forward);
        if (deltaAngle > angle)
        {
            return false;
        }

        origin.y += height / 2; // это своего рода высота
        dest.y = origin.y;
        if (Physics.Linecast(origin, dest, occlusionLayers))
        {
            return false;
        }
        return true;
    }
    Mesh CreateWedgeMesh()
    {
        Mesh mesh = new Mesh();

        int segments = 10;
        int numTriangles = (segments * 4) + 2 + 2;
        int numVertices = numTriangles * 3;
        
        Vector3[] vertices = new Vector3[numVertices];
        int[] triangles = new int[numVertices];
        
        Vector3 bottomCenter = Vector3.zero; //поз. игрока
        Vector3 bottomLeft = Quaternion.Euler(0, -angle, 0) * Vector3.forward * distance;
        Vector3 bottomRight = Quaternion.Euler(0, angle, 0) * Vector3.forward * distance;
        
        Vector3 topCenter = bottomCenter + Vector3.up * height;
        Vector3 topRight = bottomRight + Vector3.up * height;
        Vector3 topLeft = bottomLeft + Vector3.up * height;

        int vert = 0;
        //left side
        vertices[vert++] = bottomCenter;
        vertices[vert++] = bottomLeft;
        vertices[vert++] = topLeft;
        
        vertices[vert++] = topLeft;
        vertices[vert++] = topCenter;
        vertices[vert++] = bottomCenter;
        
        //right side
        vertices[vert++] = bottomCenter;
        vertices[vert++] = topCenter;
        vertices[vert++] = topRight;
        
        vertices[vert++] = topRight;
        vertices[vert++] = bottomRight;
        vertices[vert++] = bottomCenter;
        float currentAngle = -angle;
        float deltaAngle = (angle * 2) / segments;
        for (int i = 0; i < segments; ++i)
        {
            bottomLeft = Quaternion.Euler(0, currentAngle, 0) * Vector3.forward * distance;
            bottomRight = Quaternion.Euler(0, currentAngle + deltaAngle, 0) * Vector3.forward * distance;
            
            topRight = bottomRight + Vector3.up * height;
            topLeft = bottomLeft + Vector3.up * height;
            //far side
            vertices[vert++] = bottomLeft;
            vertices[vert++] = bottomRight;
            vertices[vert++] = topRight;

            vertices[vert++] = topRight;
            vertices[vert++] = topLeft;
            vertices[vert++] = bottomLeft;
            //top
            vertices[vert++] = topCenter;
            vertices[vert++] = topLeft;
            vertices[vert++] = topRight;
            //bottom
            vertices[vert++] = bottomCenter;
            vertices[vert++] = bottomRight;
            vertices[vert++] = bottomLeft;
            currentAngle += deltaAngle;
        }

        for (int i = 0; i < numVertices; ++i)
        {
            triangles[i] = i;
        }
        mesh.vertices = vertices; //вершины
        mesh.triangles = triangles; //треугольники
        mesh.RecalculateNormals(); //расчёт нормалей обязательно иначе ничё не сработает
        
        return mesh;
    }
    
    private void OnValidate()//Вызывается при изменении з-н в инспекторе
    {
        mesh = CreateWedgeMesh();
        scanInterval = 1.0f / scanFrequency;
    }

    private void OnDrawGizmos() //Рисует мешы
    {
        if (mesh)
        {
            Gizmos.color = meshColor;
            Gizmos.DrawMesh(mesh, transform.position, transform.rotation);
        }
        
        Gizmos.DrawWireSphere(transform.position,distance);
        for (int i = 0; i < count; ++i)
        {
            Gizmos.DrawSphere(colliders[i].transform.position,0.2f);
        }

        Gizmos.color = Color.green;
        foreach (var obj in Objects)
        {
            Gizmos.DrawSphere(obj.transform.position,0.2f);
        }
    }
}
