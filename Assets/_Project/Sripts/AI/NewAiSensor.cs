using System;
using System.Collections.Generic;
using UnityEngine;

public class NewAiSensor : MonoBehaviour
{
    [Header("Vision")]
    [SerializeField] private float distance = 10f;
    [SerializeField] private float viewAngle = 35f;
    [SerializeField] private float eyeHeight = 1.2f;
    [SerializeField] private LayerMask layers;
    [SerializeField] private LayerMask enemyOcclusionLayers;
    [SerializeField] private LayerMask valuableOcclusionLayers;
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

    public HashSet<EnemyObj> EnemyObjects { get; private set; } = new();
    public HashSet<ValuablesObj> ValuableObjects { get; private set; } = new();

    public EnemyObj BestEnemy { get; private set; }
    public ValuablesObj BestValuable { get; private set; }

    public Vector3 BestEnemyAimPoint => bestEnemyAimPoint;
    public bool HasBestEnemyAimPoint => BestEnemy != null;

    public bool HasEnemy => BestEnemy != null;
    public bool HasValuable => BestValuable != null;
    public bool IsVisionObj => HasEnemy || HasValuable;

    public event Action OnVisionUpdated;

    private Collider[] colliders;
    private float scanTimer;
    private int lastOverlapCount;
    private Transform selfRoot;

    private EnemyObj previousBestEnemy;
    private ValuablesObj previousBestValuable;
    private bool previousIsVisionObj;

    private readonly Dictionary<EnemyObj, Vector3> enemySightPoints = new();
    private readonly Dictionary<ValuablesObj, Vector3> valuableSightPoints = new();

    private Vector3 bestEnemyAimPoint;
    private Vector3 bestValuableSightPoint;

    private void Awake()
    {
        colliders = new Collider[Mathf.Max(1, maxColliders)];
        selfRoot = transform.root;
    }

    private void OnValidate()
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
        enemySightPoints.Clear();
        valuableSightPoints.Clear();

        BestEnemy = null;
        BestValuable = null;
        bestEnemyAimPoint = default;
        bestValuableSightPoint = default;

        float bestEnemyScore = float.MinValue;
        float bestValuableScore = float.MinValue;

        lastOverlapCount = Physics.OverlapSphereNonAlloc(
            transform.position,
            distance,
            colliders,
            layers,
            QueryTriggerInteraction.Collide
        );

        if (debugVerbose)
            Debug.Log($"[{name}] Overlap count: {lastOverlapCount}");

        if (lastOverlapCount <= 0)
        {
            HandleDebugStateChanges();
            OnVisionUpdated?.Invoke();
            return;
        }

        Vector3 myPos = transform.position;
        int count = Mathf.Min(lastOverlapCount, colliders.Length);

        for (int i = 0; i < count; i++)
        {
            Collider col = colliders[i];
            if (col == null)
                continue;

            if (IsSelfCollider(col))
                continue;

            if (!IsInSight(col, out Vector3 visiblePoint))
                continue;

            EnemyObj enemy = col.GetComponentInParent<EnemyObj>();
            if (enemy != null)
            {
                EnemyObjects.Add(enemy);
                enemySightPoints[enemy] = visiblePoint;

                float score = GetEnemyScore(enemy, myPos);

                if (debugVerbose)
                    Debug.Log($"[{name}] Enemy visible: {enemy.name}, score={score:F2}, danger={enemy.danger:F2}");

                if (score > bestEnemyScore)
                {
                    bestEnemyScore = score;
                    BestEnemy = enemy;
                    bestEnemyAimPoint = visiblePoint;
                }

                continue;
            }

            ValuablesObj valuable = col.GetComponentInParent<ValuablesObj>();
            if (valuable != null)
            {
                ValuableObjects.Add(valuable);
                valuableSightPoints[valuable] = visiblePoint;

                float score = GetValuableScore(valuable, myPos);

                if (debugVerbose)
                    Debug.Log($"[{name}] Valuable visible: {valuable.name}, score={score:F2}, cost={valuable.cost:F2}");

                if (score > bestValuableScore)
                {
                    bestValuableScore = score;
                    BestValuable = valuable;
                    bestValuableSightPoint = visiblePoint;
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
        float sqrDist = (enemy.transform.position - myPos).sqrMagnitude;
        return enemy.danger - sqrDist * 0.05f;
    }

    private float GetValuableScore(ValuablesObj valuable, Vector3 myPos)
    {
        float sqrDist = (valuable.transform.position - myPos).sqrMagnitude;
        return valuable.cost - sqrDist * 0.05f;
    }

    public bool IsInSight(Collider targetCollider, out Vector3 visiblePoint)
    {
        visiblePoint = default;

        if (targetCollider == null)
            return false;

        Vector3 eye = GetEyePosition();
        Bounds bounds = targetCollider.bounds;
        Vector3 toCenter = bounds.center - eye;

        if (toCenter.sqrMagnitude > distance * distance)
            return false;

        LayerMask occlusionMask = GetOcclusionMask(targetCollider);
        Vector3[] points = GetVisibilityPoints(targetCollider, eye);

        for (int i = 0; i < points.Length; i++)
        {
            Vector3 point = points[i];
            Vector3 dir = point - eye;

            if (dir.sqrMagnitude > distance * distance)
                continue;

            float angle = Vector3.Angle(transform.forward, dir);
            if (angle > viewAngle)
                continue;

            bool blocked = Physics.Linecast(
                eye,
                point,
                occlusionMask,
                QueryTriggerInteraction.Ignore
            );

            if (!blocked)
            {
                visiblePoint = point;

                if (debugDrawSightRays)
                    Debug.DrawLine(eye, point, Color.green, scanInterval);

                return true;
            }

            if (debugDrawSightRays)
                Debug.DrawLine(eye, point, Color.red, scanInterval);
        }

        return false;
    }

    private Vector3[] GetVisibilityPoints(Collider col, Vector3 eye)
    {
        Bounds b = col.bounds;
        Vector3 c = b.center;
        Vector3 e = b.extents;

        const float k = 0.9f;

        float yOffset = e.y * k;
        float xOffset = e.x * k;
        float zOffset = e.z * k;

        Vector3 upOffset = new Vector3(0f, yOffset, 0f);
        Vector3 rightOffset = new Vector3(xOffset, 0f, 0f);
        Vector3 forwardOffset = new Vector3(0f, 0f, zOffset);

        return new Vector3[]
        {
            c,
            c + rightOffset,
            c - rightOffset,
            c + forwardOffset,
            c - forwardOffset,
            c + upOffset,
            c - upOffset,
            col.ClosestPoint(eye)
        };
    }

    private LayerMask GetOcclusionMask(Collider targetCollider)
    {
        if (targetCollider == null)
            return 0;

        if (targetCollider.GetComponentInParent<EnemyObj>() != null)
            return enemyOcclusionLayers;

        if (targetCollider.GetComponentInParent<ValuablesObj>() != null)
            return valuableOcclusionLayers;

        return 0;
    }

    private bool IsSelfCollider(Collider col)
    {
        return col != null && col.transform.root == selfRoot;
    }

    private Vector3 GetEyePosition()
    {
        return transform.position + Vector3.up * eyeHeight;
    }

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
        Vector3 eye = GetEyePosition();

        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(center, distance);

        Gizmos.color = coneRayColor;
        Gizmos.DrawLine(eye, eye + transform.forward * distance);

        Vector3 upRay = Quaternion.AngleAxis(-viewAngle, transform.right) * transform.forward;
        Vector3 downRay = Quaternion.AngleAxis(viewAngle, transform.right) * transform.forward;
        Vector3 leftRay = Quaternion.AngleAxis(-viewAngle, transform.up) * transform.forward;
        Vector3 rightRay = Quaternion.AngleAxis(viewAngle, transform.up) * transform.forward;

        Gizmos.DrawLine(eye, eye + upRay.normalized * distance);
        Gizmos.DrawLine(eye, eye + downRay.normalized * distance);
        Gizmos.DrawLine(eye, eye + leftRay.normalized * distance);
        Gizmos.DrawLine(eye, eye + rightRay.normalized * distance);

        Gizmos.color = overlapColor;
        if (colliders != null)
        {
            int count = Mathf.Min(lastOverlapCount, colliders.Length);
            for (int i = 0; i < count; i++)
            {
                Collider col = colliders[i];
                if (col == null)
                    continue;

                Gizmos.DrawSphere(col.bounds.center, 0.12f);
            }
        }

        Gizmos.color = enemyColor;
        foreach (EnemyObj enemy in EnemyObjects)
        {
            if (enemy == null)
                continue;

            Gizmos.DrawSphere(enemy.transform.position, 0.20f);

            if (enemySightPoints.TryGetValue(enemy, out Vector3 sightPoint))
            {
                Gizmos.DrawSphere(sightPoint, 0.08f);
                Gizmos.DrawLine(eye, sightPoint);
            }
        }

        Gizmos.color = valuableColor;
        foreach (ValuablesObj valuable in ValuableObjects)
        {
            if (valuable == null)
                continue;

            Gizmos.DrawCube(valuable.transform.position, Vector3.one * 0.22f);

            if (valuableSightPoints.TryGetValue(valuable, out Vector3 sightPoint))
            {
                Gizmos.DrawSphere(sightPoint, 0.08f);
                Gizmos.DrawLine(eye, sightPoint);
            }
        }

        if (BestEnemy != null)
        {
            Gizmos.color = bestEnemyColor;
            Gizmos.DrawWireSphere(BestEnemy.transform.position, 0.45f);
            Gizmos.DrawSphere(bestEnemyAimPoint, 0.12f);
            Gizmos.DrawLine(eye, bestEnemyAimPoint);
        }

        if (BestValuable != null)
        {
            Gizmos.color = bestValuableColor;
            Gizmos.DrawWireCube(BestValuable.transform.position, Vector3.one * 0.55f);
            Gizmos.DrawSphere(bestValuableSightPoint, 0.12f);
            Gizmos.DrawLine(eye, bestValuableSightPoint);
        }
    }
}