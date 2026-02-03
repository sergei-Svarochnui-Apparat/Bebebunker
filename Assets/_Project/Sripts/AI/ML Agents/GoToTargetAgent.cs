using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GoToTargetAgent : Agent
{
    [Header("HP")]
    public int minHp = 20;
    public int maxHp = 70;

    [Header("Targets (3)")]
    public Transform[] targets = new Transform[3];

    [Header("Damage per target: 30 / 50 / 60")]
    public int[] damages = new int[3] { 30, 50, 60 };

    [Header("Point value (optional, for real trade-off)")]
    public float[] pointValue = new float[3] { 0.0f, 0.0f, 0.0f };

    [Header("Spawn on NavMesh")]
    public Vector3 spawnCenter = Vector3.zero;
    public float spawnRadius = 12f;
    public float sampleRadius = 2f;

    [Header("Movement")]
    public float arriveDistance = 1.2f;

    [Header("Reward tuning")]
    public float aliveReward = 0.5f;
    public float deathPenalty = -1.0f;
    public float hpLeftScale = 0.01f;
    public float timePenalty = -0.001f;

    [Header("Debug")]
    public bool debugLogs = true;
    public bool debugGizmos = true;
    public int logEveryNEpisodes = 10;

    private NavMeshAgent nav;
    public int hp;

    private bool hasChosen;
    private int chosenIndex;

    // --- Debug / stats ---
    private int episode;
    private int stepsThisEpisode;
    private float rewardThisEpisode;

    private int survivedCount;
    private int diedCount;
    private int optimalChoiceCount; // "оптимально" по нашему критерию
    private int safeChoiceCount;    // выбрал минимальный урон

    public override void Initialize()
    {
        nav = GetComponent<NavMeshAgent>();
    }

    public override void OnEpisodeBegin()
    {
        episode++;
        stepsThisEpisode = 0;
        rewardThisEpisode = 0f;

        hp = Random.Range(minHp, maxHp + 1);

        hasChosen = false;
        chosenIndex = -1;

        // Важно: ResetPath/SetDestination требует агента на NavMesh
        if (nav.isOnNavMesh)
        {
            nav.ResetPath();
            nav.velocity = Vector3.zero;
        }

        // Рандомим позицию агента на NavMesh
        if (RandomNavMeshPoint(spawnCenter, spawnRadius, out var agentPos))
        {
            // Warp безопаснее, но тоже требует NavMesh (обычно ок если SamplePosition сработал)
            nav.Warp(agentPos);
        }

        // Рандомим позиции 3 точек на NavMesh
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] == null) continue;
            if (RandomNavMeshPoint(spawnCenter, spawnRadius, out var p))
                targets[i].position = p;
        }

        RequestDecision();

        if (debugLogs && (episode % logEveryNEpisodes == 0))
        {
            Debug.Log($"[EP {episode}] start | hp={hp}");
        }
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(Mathf.InverseLerp(minHp, maxHp, hp));

        sensor.AddObservation(damages[0] / 60f);
        sensor.AddObservation(damages[1] / 60f);
        sensor.AddObservation(damages[2] / 60f);

        sensor.AddObservation(pointValue[0]);
        sensor.AddObservation(pointValue[1]);
        sensor.AddObservation(pointValue[2]);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        stepsThisEpisode++;
        AddReward(timePenalty);
        rewardThisEpisode += timePenalty;

        // Выбираем цель только один раз за эпизод
        if (!hasChosen)
        {
            int choice = Mathf.Clamp(actions.DiscreteActions[0], 0, 2);

            if (targets == null || targets.Length < 3 || targets[choice] == null)
            {
                AddReward(-0.5f);
                rewardThisEpisode += -0.5f;
                EndEpisode();
                return;
            }

            chosenIndex = choice;
            hasChosen = true;

            if (!nav.isOnNavMesh)
            {
                // Если агент не на NavMesh — это ключевая причина “ничего не работает”
                AddReward(-0.5f);
                rewardThisEpisode += -0.5f;

                if (debugLogs)
                    Debug.LogWarning($"[EP {episode}] agent is NOT on NavMesh. choice={chosenIndex}. End.");

                EndEpisode();
                return;
            }

            nav.SetDestination(targets[chosenIndex].position);

            if (debugLogs && (episode % logEveryNEpisodes == 0))
            {
                Debug.Log($"[EP {episode}] choose={chosenIndex} dmg={damages[chosenIndex]} hp={hp} dest={targets[chosenIndex].position}");
            }
        }

        // Проверяем достижение
        if (hasChosen && !nav.pathPending && nav.remainingDistance <= arriveDistance)
        {
            ResolveArrival();
        }
    }

    private void ResolveArrival()
    {
        int damage = damages[chosenIndex];
        int hpAfter = hp - damage;

        // ---- "Оптимальность" для дебага ----
        // критерий 1: выжить (предпочтение любой точки, где hpAfter>0)
        // критерий 2: среди выживающих — максимум hpAfter (самая безопасная)
        int bestIndexBySafety = GetBestIndexBySafety(hp);

        if (chosenIndex == 0) safeChoiceCount++; // 0 = минимальный урон при твоих damages (30)

        if (chosenIndex == bestIndexBySafety) optimalChoiceCount++;

        if (hpAfter <= 0)
        {
            AddReward(deathPenalty);
            rewardThisEpisode += deathPenalty;

            diedCount++;

            if (debugLogs && (episode % logEveryNEpisodes == 0))
            {
                Debug.Log($"[EP {episode}] RESULT: DIED | choice={chosenIndex} dmg={damage} hp={hp} steps={stepsThisEpisode} epReward={rewardThisEpisode:F3} bestSafe={bestIndexBySafety}");
            }

            EndEpisode();
            return;
        }

        // Выжил
        AddReward(aliveReward);
        rewardThisEpisode += aliveReward;

        AddReward(pointValue[chosenIndex]);
        rewardThisEpisode += pointValue[chosenIndex];

        AddReward(hpAfter * hpLeftScale);
        rewardThisEpisode += (hpAfter * hpLeftScale);

        survivedCount++;

        if (debugLogs && (episode % logEveryNEpisodes == 0))
        {
            Debug.Log($"[EP {episode}] RESULT: SURVIVED | choice={chosenIndex} dmg={damage} hp={hp}->{hpAfter} steps={stepsThisEpisode} epReward={rewardThisEpisode:F3} bestSafe={bestIndexBySafety}");
            Debug.Log($"[STATS up to EP {episode}] survive={(float)survivedCount/(survivedCount+diedCount):P1} | optimal={(float)optimalChoiceCount/episode:P1} | chose30={(float)safeChoiceCount/episode:P1}");
        }

        EndEpisode();
    }

    // "Лучший" выбор для дебага: среди точек, где hpAfter>0, выбираем максимум hpAfter (самая безопасная).
    // Если выжить нельзя нигде — вернёт 0 (всё равно).
    private int GetBestIndexBySafety(int hpNow)
    {
        int best = 0;
        int bestHpAfter = int.MinValue;

        for (int i = 0; i < 3; i++)
        {
            int after = hpNow - damages[i];
            // считаем только те, где выживает
            if (after > 0 && after > bestHpAfter)
            {
                bestHpAfter = after;
                best = i;
            }
        }

        // если выжить нельзя ни на одной — bestHpAfter останется MinValue
        // тогда просто вернём 0
        return bestHpAfter == int.MinValue ? 0 : best;
    }

    private bool RandomNavMeshPoint(Vector3 center, float range, out Vector3 result)
    {
        for (int i = 0; i < 15; i++)
        {
            Vector3 random = center + Random.insideUnitSphere * range;
            random.y = center.y;

            if (NavMesh.SamplePosition(random, out var hit, sampleRadius, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }

        result = center;
        return false;
    }

    private void OnDrawGizmos()
    {
        if (!debugGizmos || targets == null) return;

        // Линии к целям: выбранная — толще через двойной рисунок (простая имитация)
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] == null) continue;

            Gizmos.color = (i == chosenIndex && hasChosen) ? Color.green : Color.gray;
            Gizmos.DrawLine(transform.position, targets[i].position);

            // маленькая сфера у точки
            Gizmos.DrawSphere(targets[i].position, 0.2f);
        }

        // радиус достижения
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, arriveDistance);
    }
}
