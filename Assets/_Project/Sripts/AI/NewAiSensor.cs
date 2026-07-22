using System;
using System.Collections.Generic;
using UnityEngine;

public class NewAiSensor : MonoBehaviour
{
    [Header("Vision")]
    [SerializeField] private float distance = 10f;
    [SerializeField] private float viewAngle = 35f; // полуугол конуса
    [SerializeField] private float eyeHeight = 1.2f;
    [SerializeField] private LayerMask layers;
    [SerializeField] private LayerMask occlusionLayers;
    [SerializeField] private float scanInterval = 0.33f;
    [SerializeField] private int maxColliders = 25;

    [Header("Gizmos")]
    [SerializeField] private bool drawGizmos = true;
    [SerializeField] private bool drawOnlyWhenSelected = false;
    [SerializeField] private Color enemyColor = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private Color valuableColor = new Color(1f, 0.9f, 0.2f, 1f);
    [SerializeField] private Color bestEnemyColor = Color.red;
    [SerializeField] private Color bestValuableColor = Color.yellow;
    [SerializeField] private Color overlapColor = Color.gray;
    [SerializeField] private Color coneRayColor = Color.cyan;

    [Header("Debug")]
    [SerializeField] private bool debugLogs = false;
    [SerializeField] private bool debugVerbose = false;
    [SerializeField] private bool debugDrawSightRays = false;

    public HashSet<EnemyObj> EnemyObjects { get; private set; } = new(); //3-5 бакетов по разному
    public HashSet<ValuablesObj> ValuableObjects { get; private set; } = new();

    public EnemyObj BestEnemy { get; private set; }
    public ValuablesObj BestValuable { get; private set; }

    public bool HasEnemy => BestEnemy != null;
    public bool HasValuable => BestValuable != null;
    public bool IsVisionObj => HasEnemy || HasValuable;

    public event Action OnVisionUpdated;

    private Collider[] colliders;
    private float scanTimer;
    private int lastOverlapCount;

    private EnemyObj previousBestEnemy;
    private ValuablesObj previousBestValuable;
    private bool previousIsVisionObj;

    private void Awake()
    {
        colliders = new Collider[Mathf.Max(1, maxColliders)];
    }

    private void OnValidate() //Срабатывает только в инспекторе когда редачишь
    {
        if (maxColliders < 1)
            maxColliders = 1;
    }

    private void Start()
    {
        scanTimer = scanInterval;
    }

    private void FixedUpdate()
    {
        scanTimer -= Time.fixedDeltaTime;
        if (scanTimer > 0f)
            return;

        scanTimer = scanInterval;
        Scan();
    }

    private void Scan()
    {
        EnemyObjects.Clear();
        ValuableObjects.Clear();

        BestEnemy = null;
        BestValuable = null;

        float bestEnemyScore = float.MinValue; 
        float bestValuableScore = float.MinValue;//-3.40282347E+38

        lastOverlapCount = Physics.OverlapSphereNonAlloc(transform.position, distance, colliders, layers, QueryTriggerInteraction.Collide); //без аллокации

        if (debugVerbose)
            Debug.Log($"[{name}] Overlap count: {lastOverlapCount}");

        if (lastOverlapCount <= 0)
        {
            HandleDebugStateChanges(); //
            OnVisionUpdated?.Invoke(); //
            return;
        }

        Vector3 myPos = transform.position;

        for (int i = 0; i < lastOverlapCount; i++)
        {
            Collider col = colliders[i];
            if (col == null)
                continue; //уход на следующую итерацию

            GameObject obj = col.gameObject;
            if (obj == gameObject)
                continue; //уход на следующую итерацию

            if (!IsInSight(obj, col))
                continue; //уход на следующую итерацию

            if (obj.TryGetComponent(out EnemyObj enemy))
            {
                EnemyObjects.Add(enemy);

                float score = GetEnemyScore(enemy, myPos);
                if (debugVerbose)
                    Debug.Log($"[{name}] Enemy visible: {enemy.name}, score={score:F2}, danger={enemy.danger:F2}");

                if (score > bestEnemyScore)
                {
                    bestEnemyScore = score;
                    BestEnemy = enemy;
                }

                continue;
            }

            if (obj.TryGetComponent(out ValuablesObj valuable))
            {
                ValuableObjects.Add(valuable);

                float score = GetValuableScore(valuable, myPos);
                if (debugVerbose)
                    Debug.Log($"[{name}] Valuable visible: {valuable.name}, score={score:F2}, cost={valuable.cost:F2}");

                if (score > bestValuableScore)
                {
                    bestValuableScore = score;
                    BestValuable = valuable;
                }
            }
            
        }

        HandleDebugStateChanges();
        OnVisionUpdated?.Invoke();
    }

    private void HandleDebugStateChanges()
    {
        if (!debugLogs)
        {
            previousBestEnemy = BestEnemy;
            previousBestValuable = BestValuable;
            previousIsVisionObj = IsVisionObj;
            return;
        }

        if (previousIsVisionObj != IsVisionObj)
            Debug.Log($"[{name}] IsVisionObj changed -> {IsVisionObj}");

        if (previousBestEnemy != BestEnemy)
        {
            string oldName = previousBestEnemy != null ? previousBestEnemy.name : "none";
            string newName = BestEnemy != null ? BestEnemy.name : "none";
            Debug.Log($"[{name}] BestEnemy changed: {oldName} -> {newName}");
        }

        if (previousBestValuable != BestValuable)
        {
            string oldName = previousBestValuable != null ? previousBestValuable.name : "none";
            string newName = BestValuable != null ? BestValuable.name : "none";
            Debug.Log($"[{name}] BestValuable changed: {oldName} -> {newName}");
        }

        if (debugVerbose)
            Debug.Log($"[{name}] Visible enemies: {EnemyObjects.Count}, valuables: {ValuableObjects.Count}");

        previousBestEnemy = BestEnemy;
        previousBestValuable = BestValuable;
        previousIsVisionObj = IsVisionObj;
    }

    private float GetEnemyScore(EnemyObj enemy, Vector3 myPos)
    {
        float sqrDist = (enemy.transform.position - myPos).sqrMagnitude; //аналог Vector3.Distance, но по производительности быстрее
        return enemy.danger - sqrDist * 0.05f; //
    }

    private float GetValuableScore(ValuablesObj valuable, Vector3 myPos)
    {
        float sqrDist = (valuable.transform.position - myPos).sqrMagnitude;
        Debug.Log(sqrDist);
        Debug.Log(valuable.cost - sqrDist * 0.05f);
        return valuable.cost - sqrDist * 0.05f;
    }

    public bool IsInSight(GameObject obj, Collider targetCollider = null)
    {
        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 target = targetCollider != null ? targetCollider.bounds.center : obj.transform.position;

        Vector3 direction = target - eye;

        if (direction.sqrMagnitude > distance * distance)
        {
            if (debugVerbose)
                Debug.Log($"[{name}] {obj.name} не прошел по дистанции.");

            if (debugDrawSightRays)
                Debug.DrawLine(eye, target, Color.gray, scanInterval);

            return false;
        }

        float deltaAngle = Vector3.Angle(transform.forward, direction);
        if (deltaAngle > viewAngle)
        {
            if (debugVerbose)
                Debug.Log($"[{name}] {obj.name} не прошел по 3D углу. angle={deltaAngle:F2}, max={viewAngle:F2}");

            if (debugDrawSightRays)
                Debug.DrawLine(eye, target, Color.blue, scanInterval);

            return false;
        }

        if (Physics.Linecast(eye, target, occlusionLayers))
        {
            if (debugVerbose)
                Debug.Log($"[{name}] {obj.name} перекрыт препятствием.");

            if (debugDrawSightRays)
                Debug.DrawLine(eye, target, Color.red, scanInterval);

            return false;
        }

        if (debugDrawSightRays)
            Debug.DrawLine(eye, target, Color.green, scanInterval);

        return true;
    }
    //

    private void OnDrawGizmos()
    {
        if (!drawGizmos || drawOnlyWhenSelected)
            return;

        DrawGizmosInternal();
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos)
            return;

        DrawGizmosInternal();
    }

    private void DrawGizmosInternal()
    {
        Vector3 center = transform.position;
        Vector3 eye = center + Vector3.up * eyeHeight;

        // Радиус
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(center, distance);

        // Центральный луч
        Gizmos.color = coneRayColor;
        Gizmos.DrawLine(eye, eye + transform.forward * distance);

        // Границы "конуса" 4 лучами
        Vector3 upRay = Quaternion.AngleAxis(-viewAngle, transform.right) * transform.forward;
        Vector3 downRay = Quaternion.AngleAxis(viewAngle, transform.right) * transform.forward;
        Vector3 leftRay = Quaternion.AngleAxis(-viewAngle, transform.up) * transform.forward;
        Vector3 rightRay = Quaternion.AngleAxis(viewAngle, transform.up) * transform.forward;

        Gizmos.DrawLine(eye, eye + upRay.normalized * distance);
        Gizmos.DrawLine(eye, eye + downRay.normalized * distance);
        Gizmos.DrawLine(eye, eye + leftRay.normalized * distance);
        Gizmos.DrawLine(eye, eye + rightRay.normalized * distance);

        // Все overlap-кандидаты
        Gizmos.color = overlapColor;
        if (colliders != null)
        {
            for (int i = 0; i < lastOverlapCount && i < colliders.Length; i++)
            {
                if (colliders[i] != null)
                    Gizmos.DrawSphere(colliders[i].transform.position, 0.12f);
            }
        }

        // Все видимые враги
        Gizmos.color = enemyColor;
        foreach (EnemyObj enemy in EnemyObjects)
        {
            if (enemy == null) continue;
            Gizmos.DrawSphere(enemy.transform.position, 0.20f);
        }

        // Все видимые ценности
        Gizmos.color = valuableColor;
        foreach (ValuablesObj valuable in ValuableObjects)
        {
            if (valuable == null) continue;
            Gizmos.DrawCube(valuable.transform.position, Vector3.one * 0.22f);
        }

        // Лучшая вражеская цель
        if (BestEnemy != null)
        {
            Gizmos.color = bestEnemyColor;
            Gizmos.DrawWireSphere(BestEnemy.transform.position, 0.45f);
            Gizmos.DrawLine(eye, BestEnemy.transform.position);
        }

        // Лучшая ценность
        if (BestValuable != null)
        {
            Gizmos.color = bestValuableColor;
            Gizmos.DrawWireCube(BestValuable.transform.position, Vector3.one * 0.55f);
            Gizmos.DrawLine(eye, BestValuable.transform.position);
        }
    }
}