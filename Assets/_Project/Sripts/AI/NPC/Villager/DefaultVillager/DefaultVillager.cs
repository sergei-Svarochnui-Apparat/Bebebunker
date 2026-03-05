using System;
using UnityEngine;
using UnityEngine.AI;
public class DefaultVillager : Villager
{
    public VillagerStateMachine stateMachine => _stateMachine;
    private VillagerStateMachine _stateMachine;
    public AIManager _aiManager {get; private set;}
    
    [Header("Маршруты NPC")]//Получаем эти вещи через спавнер
    public Transform[] DefDotNpc;
    public Transform EatDot;
    public Transform SentimentDot;
    
    public DefaultVillager()
    {
        _stateMachine = new VillagerStateMachine();
    }
    public void TransitionEat()
    {
        _stateMachine.TransitionTo(_stateMachine.EatState);
    }
    public void TransitionSentiment()
    {
        _stateMachine.TransitionTo(_stateMachine.Sentiment);
    }
    public void TransitionEnergy()
    {
        _stateMachine.TransitionTo(_stateMachine.EnergyState);
    }
    // public void TransitionTo(IVillagerState state) //Надо додумать возможно несколько методов можно сократить до 1-ого
    // {
    //     _stateMachine.TransitionTo(state);
    // }
    public override void TransitionToEnergyLongState()
    {
        _stateMachine.TransitionTo(_stateMachine.EnergyLongState);
    }
    public override void TransitionToDefState()
    {
        _stateMachine.TransitionTo(_stateMachine.DefaultState);
    }
    public override void InitializeStateMachine()
    {
        _stateMachine.Init(this, _stateMachine.DefaultState);
    }
    public void TransitionToVisibility()
    {
        _stateMachine.TransitionTo(_stateMachine.VisibilityState);
    }
    public void TransitionToAttack()
    {
        _stateMachine.TransitionTo(_stateMachine.AttackState);
    }
    void Awake()
    {
        _aiManager = GetComponent<AIManager>();
    }
    public override void Start()
    {
        _aiManager.OnDefault += TransitionToDefState;
        _aiManager.OnEat += TransitionEat;
        _aiManager.OnEnergy += TransitionEnergy;
        _aiManager.OnSentiment += TransitionSentiment;
        _aiManager.OnEnergyLong += TransitionToEnergyLongState;
        _aiManager.OnVisibility += TransitionToVisibility;
        _aiManager.OnAttack += TransitionToAttack;
        base.Start();
    }
    public void Update()
    {
        _stateMachine.Execute();
    }
    public override void OnDestroy()
    {
        _aiManager.OnDefault -= TransitionToDefState;
        _aiManager.OnEat -= TransitionEat;
        _aiManager.OnEnergy -= TransitionEnergy;
        _aiManager.OnSentiment -= TransitionSentiment;
        _aiManager.OnEnergyLong -= TransitionToEnergyLongState; //эти подписки работают через таймер
        _aiManager.OnVisibility -= TransitionToVisibility;
        _aiManager.OnAttack -= TransitionToAttack;
        
        base.OnDestroy();
    }
}
