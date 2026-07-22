using UnityEngine;

public class AiTargetingSystem : MonoBehaviour
{
    //Штрафы: чем выше штраф за какой-то параметр тем менее интересна цель
    public float memorySpan = 3.0f; 
    public float distanceWeight = 1.0f; //близость важнее всего,ставь выше
    public float angleWeight = 1.0f; //Очень важно видеть цель прямо тогда ставь выше
    public float ageWeight = 1.0f; //чем выше тем сильнее будет штрафовать старые цели
    
    
    //Некие приоритеты можно ещё несколько добавить и протестить к примеру если высокии нпс то добавлять очки?
    public bool HasTarget //есть цель
    {
        get
        {
            // if (memory.memories.Count > 0)
            // {
            //     return true;
            // }
            // return false;
            return _bestMemory != null;
        }
    }

    public GameObject Target //Объект цели
    {
        get
        {
            return _bestMemory.gameObject;
        }
    }

    public Vector3 TargetPosition //Позиция цели
    {
        get
        {
            // if (_bestMemory.gameObject == null)
            // {
            //     return _bestMemory.lastPos;
            // }
            return _bestMemory.gameObject.transform.position;
        }
    }

    public bool TargetInSight //цель в поле зрения
    {
        get
        {
            return HasTarget && _bestMemory.Age < 0.5f;
        }
    }

    public float TargetDistance //Дистанция цели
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
        //Health.Enemy += memory.DeleteNpc;
        _sensor = GetComponent<AISensor>();
    }

    void Update()
    {
        memory.UpdateSenses(_sensor); //Есть обьект
        memory.ForgetMemories(memorySpan); //Есть что очищать
        EvaluateScores();
    }

    void EvaluateScores()//Оценка результата
    {
        foreach (var memory in memory.memories)
        {
            if (memory.gameObject == null)
            {
                return;
            }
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
    float CalculateScore(AiMemory memory) //Расчёт очков пока что максимальное
    {
        float distanceScore = Normalize(memory.distance, _sensor.distance) * distanceWeight; //пример (10,20) => 1.0f - (0,5f) = 0,5 * 1 = 0,5 очков
        float angleScore = Normalize(memory.angle, _sensor.angle) * angleWeight;
        float ageScore = Normalize(memory.Age, memorySpan) * ageWeight;
        
        return distanceScore + angleScore + ageScore; //общее количество очков
    }
    
    private void OnDrawGizmos()
    {
        float maxScore = float.MinValue; //
        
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
