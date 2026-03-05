using System;
using UnityEngine;

public class AIManager : MonoBehaviour
{
    public AISensor Sensor { get; private set; }

    public event Action OnAttack;
    public event Action OnVisibility;
    public event Action OnDefault;
    public event Action OnEat;
    public event Action OnEnergy;
    public event Action OnSentiment;
    public event Action OnEnergyLong;
    public event Action OnRunToCover;
    public event Action OnFoldItem;
    

    // methods
    public void Attack()
    {
        OnAttack?.Invoke();
    }
    public void Visibility()
    {
        OnVisibility?.Invoke();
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
    public void FoldItem()
    {
        OnFoldItem?.Invoke();
    }
    public void Start()
    {
        Sensor = GetComponent<AISensor>();
    }

    private void Update()
    {
        
    }
}
