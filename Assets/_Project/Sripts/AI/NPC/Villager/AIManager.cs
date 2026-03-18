using System;
using UnityEngine;

public class AIManager : MonoBehaviour
{
<<<<<<< HEAD:Assets/_Project/Sripts/AI/NPC/Villager/AIManager.cs
    public AISensor Sensor { get; private set; }
    public AiTargetingSystem  TargetingSystem { get; private set; }
    
    public event Action OnVisionAttack;
=======
    public NewAiSensor  Sensor { get; private set; }
    
    public EnemyObj BestEnemy { get; private set; }
    public ValuablesObj BestValuable { get; private set; }
    
    public event Action OnAttack;
>>>>>>> feature/451:Assets/_Project/Sripts/AI/AIManager.cs
    public event Action OnDefault;
    public event Action OnEat;
    public event Action OnEnergy;
    public event Action OnSentiment;
    public event Action OnEnergyLong;
    public event Action OnRunToCover;
<<<<<<< HEAD:Assets/_Project/Sripts/AI/NPC/Villager/AIManager.cs
    public event Action OnFoldItem;

    // methods
    public void VisionAttack()
=======
    public event Action OnGoToLoot;
    
    // Для мозга
    public event Action OnCompleteLooting;
    
    
    public void Awake()
    {
        Sensor = GetComponent<NewAiSensor>();
    }
    
    
    private void OnEnable()
    {
        if (Sensor != null)
            Sensor.OnVisionUpdated += RefreshPerception;
    }
    
    private void OnDisable()
    {
        if (Sensor != null)
            Sensor.OnVisionUpdated -= RefreshPerception;
    }
    
    private void RefreshPerception()
    {
        BestEnemy = Sensor.BestEnemy;
        BestValuable = Sensor.BestValuable;
    }
    
    

    // methods
    public void Attack()     
>>>>>>> feature/451:Assets/_Project/Sripts/AI/AIManager.cs
    {
        OnVisionAttack?.Invoke();
    }
    public void DefaultState()
    {
        OnDefault?.Invoke();
    }
    public void Eat()
    {
        OnEat?.Invoke();
    }
    public void Energy()
    {
        OnEnergy?.Invoke();
    }
    public void Sentiment()
    {
        OnSentiment?.Invoke();
    }
    public void EnergyLong()
    {
        OnEnergyLong?.Invoke();
    }
    public void RunToCover()
    {
        OnRunToCover?.Invoke();
    }
<<<<<<< HEAD:Assets/_Project/Sripts/AI/NPC/Villager/AIManager.cs
    public void FoldItem()
    {
        OnFoldItem?.Invoke();
    }
    public void Start()
    {
        Sensor = GetComponent<AISensor>();
        TargetingSystem = GetComponent<AiTargetingSystem>();
    }
=======

    public void GoToLoot()
    {
        OnGoToLoot?.Invoke();
    }
    
    // Для мозга
    public void CompleteLooting()
    {
        OnCompleteLooting?.Invoke();
    }


    
>>>>>>> feature/451:Assets/_Project/Sripts/AI/AIManager.cs
    private void Update()
    {
        
    }
}
