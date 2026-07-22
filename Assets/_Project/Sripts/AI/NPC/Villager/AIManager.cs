using System;
using UnityEngine;

public class AIManager : MonoBehaviour
{
    public NewAiSensor  Sensor { get; private set; }
    public EnemyObj BestEnemy { get; private set; }
    public ValuablesObj BestValuable { get; private set; }
    
    public event Action OnAttack;
    public event Action OnDefault;
    public event Action OnEat;
    public event Action OnEnergy;
    public event Action OnSentiment;
    public event Action OnEnergyLong;
    public event Action OnRunToCover;
    public event Action OnGoToLoot;
    public event Action OnVisionAttack;
    public event Action OnFoldItem;
    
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
    public void VisionAttack()
    {
        OnVisionAttack?.Invoke();
    }

    public void FoldItem()
    {
        OnFoldItem?.Invoke();
    }
    public void Attack()     
    {
        OnAttack?.Invoke();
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

    public void GoToLoot()
    {
        OnGoToLoot?.Invoke();
    }
    
    // Для мозга
    public void CompleteLooting()
    {
        OnCompleteLooting?.Invoke();
    }


    
    private void Update()
    {
        
    }
}
