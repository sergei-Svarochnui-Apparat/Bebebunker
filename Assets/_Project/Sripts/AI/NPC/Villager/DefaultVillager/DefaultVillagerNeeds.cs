using UnityEngine;

public class DefaultVillagerNeeds : MonoBehaviour
{
    [Header("Параметры потребностей")]
    public float Eat { get; private set; }
    public float Sentiment { get; private set; }
    public float Energy { get; private set; }
    public float EatEndTime { get; private set; }
    public float SentimentEndTime { get; private set; }
    public float EnergyEndTime { get; private set; }
    private void Start()
    {
        Eat = 1f;
        Sentiment = 1f;
        Energy = 1f;
        EatEndTime = 40f;
        SentimentEndTime = 45f;
        EnergyEndTime = 50f;
    }
    private void Update()
    {
        Eat = Mathf.Max(0, Eat - Time.deltaTime / EatEndTime);
        Sentiment = Mathf.Max(0, Sentiment - Time.deltaTime / SentimentEndTime);
        Energy = Mathf.Max(0, Energy - Time.deltaTime / EnergyEndTime);
        
        Debug.Log("Еда: " + Eat);
        Debug.Log("Настроение: " + Sentiment);
        Debug.Log("Энергия: " + Energy);
    }
}
