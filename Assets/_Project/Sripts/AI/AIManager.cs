using System;
using UnityEngine;

public class AIManager : MonoBehaviour
{
    public NewAiSensor Sensor { get; private set; }

    public EnemyObj BestEnemy { get; private set; }
    public ValuablesObj BestValuable { get; private set; }

    public Vector3 BestEnemyAimPoint { get; private set; }
    public bool HasBestEnemyAimPoint { get; private set; }

    public event Action OnAttack;
    public event Action OnDefault;
    public event Action OnEat;
    public event Action OnEnergy;
    public event Action OnSentiment;
    public event Action OnEnergyLong;
    public event Action OnRunToCover;
    public event Action OnGoToLoot;
    public event Action OnCompleteLooting;

    private void Awake()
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
        if (Sensor == null)
        {
            BestEnemy = null;
            BestValuable = null;
            BestEnemyAimPoint = default;
            HasBestEnemyAimPoint = false;
            return;
        }

        BestEnemy = Sensor.BestEnemy;
        BestValuable = Sensor.BestValuable;

        if (Sensor.HasBestEnemyAimPoint)
        {
            BestEnemyAimPoint = Sensor.BestEnemyAimPoint;
            HasBestEnemyAimPoint = true;
        }
        else
        {
            BestEnemyAimPoint = default;
            HasBestEnemyAimPoint = false;
        }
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

    public void CompleteLooting()
    {
        OnCompleteLooting?.Invoke();
    }
}