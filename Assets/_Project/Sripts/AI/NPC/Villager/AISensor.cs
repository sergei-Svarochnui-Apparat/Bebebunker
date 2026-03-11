using UnityEngine;
using System.Collections.Generic;

public class AISensor : MonoBehaviour
{
    [Header("Общая настройка наблюдения")]
    public float distance = 10f;
    public float angle = 30f;
    public float height = 1.0f;
    public Color meshColor = Color.red;
    public LayerMask layers;
    public LayerMask occlusionLayers;
    public List<GameObject> Objects = new List<GameObject>();

    private Collider[] colliders = new Collider[25];
    private Mesh mesh;
    private int count;
    private float scanInterval;
    private float scanTimer;
    
    //public Action EnemyVision;
    //public GameObject tempObject; //{ get; private set;}
    //public GameObject memoryLastObj; //{ get; private set;}
    public bool IsVisionObj {get; private set; }

    void Start()
    {
        scanInterval = 0.33f; // пока интервал в секунду
    }

    void FixedUpdate() //раз в 1 сек проверка на сканирование
    {        
        scanTimer -= Time.deltaTime;
        if (scanTimer < 0)
        {
            scanTimer += scanInterval;
            Scan();
        }
    }
    private void Scan()
    {
        count = Physics.OverlapSphereNonAlloc(transform.position, distance, colliders, layers, QueryTriggerInteraction.Collide);
        Objects.Clear();
        for (int i = 0; i < count; ++i) //проблема это работает с одним обьектом который в зоне видимости как только появится 2-ой обьект вне зоны видимости IsVisionObj будет фальш
        {
            GameObject obj = colliders[i].gameObject;
            if (IsInSight(obj))
            {
                Objects.Add(obj);
                //IsVisionObj = true;
            }
            else
            {
                //IsVisionObj = false;
            }
        }
        
        //if (Objects[0].gameObject )
        //Debug.Log($"Видимых объектов: {Objects.Count}, IsVisionObj = {IsVisionObj}");
        //Debug.Log(IsVisionObj);
        // if (count > 0 && Objects) //пробую я когда заднюю давал
        // {
        //     //tempObject = colliders[0].gameObject; // Первый попавшийся
        //     //memoryLastObj = tempObject;
        //     IsVisionObj = true;
        // }
        // else
        // {
        //     //tempObject = null;
        //     IsVisionObj = false;
        //     //return;
        // }
        
        // if (tempObject != null && IsInSight(tempObject))
        // {
        //     //EnemyVision.Invoke();
        //     IsVisionObj = true;
        // }
        // else
        // {
        //     IsVisionObj = false;
        // }
    }
    public bool IsInSight(GameObject obj)
    {
        if (obj.gameObject == this.gameObject)
        {
            return false;
        }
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
        
        if (Physics.Linecast(origin, dest, out RaycastHit hitInfo, occlusionLayers)) //occlusionLayers(маска слоев) - Какие объекты считать препятствиями?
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

    public int Filter(GameObject[] buffer, string layerName) //фильтрация объектов
    {
        int layer = LayerMask.NameToLayer(layerName);
        int count = 0;
        foreach (var obj in Objects)
        {
            if(obj.layer == layer)
            {
                buffer[count++] = obj;
            }

            if (buffer.Length == count)
            {
                break;
            }
        }
        return count;
    }
}