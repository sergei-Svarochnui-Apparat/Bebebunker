using UnityEngine;

public class AiTargetingSystem : MonoBehaviour
{
    public float memorySpan = 3.0f;
    public float distanceWeight = 1.0f;
    public float angleWeight = 1.0f;
    public float ageWeight = 1.0f;

    public bool HasTarget
    {
        get
        {
            return _bestMemory != null;
        }
    }

    public GameObject Target
    {
        get
        {
            return _bestMemory.gameObject;
        }
    }

    public Vector3 TargetPosition
    {
        get
        {
            return _bestMemory.gameObject.transform.position;
        }
    }

    public bool TargetInSight
    {
        get
        {
            return _bestMemory.Age < 0.5f; //seconds
        }
    }

    public float TargetDistance
    {
        get
        {
            return _bestMemory.distance;
        }
    }
    
    AiSensoryMemory memory = new AiSensoryMemory(10);
    private AISensor _sensor;
    private AiMemory _bestMemory;

    void Start()
    {
        _sensor = GetComponent<AISensor>();
    }

    void Update()
    {
        memory.UpdateSenses(_sensor);
        memory.ForgetMemories(memorySpan);
        EvaluateScores();
        
    }

    void EvaluateScores()
    {
        foreach (var memory in memory.memories)
        {
            memory.score = CalculateScore(memory);
            if (_bestMemory == null || memory.score > _bestMemory.score)
            {
                _bestMemory = memory;
            }
        }
    }

    float Normalize(float value, float maxValue)
    {
        return 1.0f - (value / maxValue);
    }
    float CalculateScore(AiMemory memory)
    {
        float distanceScore = Normalize(memory.distance, _sensor.distance) * distanceWeight;
        float angleScore = Normalize(memory.angle, _sensor.angle) * angleWeight;
        float ageScore = Normalize(memory.Age, memorySpan) * ageWeight;
        return distanceScore + angleScore + ageScore;
    }

    private void OnDrawGizmos()
    {
        float maxScore = float.MinValue;
        
        foreach (var memory in memory.memories)
        {
            maxScore = Mathf.Max(maxScore, memory.score);
        }
        foreach (var memory in memory.memories)
        {
            Color color = Color.red;
            if (memory == _bestMemory)
            {
                color = Color.yellow;
            }
            color.a = memory.score / maxScore;
            Gizmos.color = color;
            Gizmos.DrawSphere(memory.position, 0.2f);
        }
    }
}
