using System;
using UnityEngine;
using UnityEngine.AI;
public class BaseVillager : Villager
{
    public VillagerStateMachine stateMachine => _stateMachine;
    private VillagerStateMachine _stateMachine;
    
    [Header("NeedsParameters")]
    public float Eat { get; set; }
    public float Sentiment { get; set; }
    public float Energy { get; set; }
    public float EatEndTime { get; set; }
    public float SentimentEndTime { get; set; }
    public float EnergyEndTime { get; set; }

    [Header("Маршруты NPC")] 
    public Transform[] DefDotNpc;
    public Transform EatDot;
    public Transform SentimentDot;
    
    public BaseVillager()
    {
        _stateMachine = new VillagerStateMachine();
    }

    public void TransitionTo(IVillagerState state) // доделать
    {
        _stateMachine.TransitionTo(state);
    }
    public override void TransitionToEnergyLongState()//метод для ивента
    {
        _stateMachine.TransitionTo(_stateMachine.EnergyLongState);
    }
    public override void TransitionToDefState()
    {
        _stateMachine.TransitionTo(_stateMachine.DefaultState);
    }
    public override void InitializeStateMachine()//это сделано для переопределения состояния
    {
        _stateMachine.Init(this, _stateMachine.DefaultState);
    }
    
    public override void Start()
    {        
        base.Start();
        Eat = 1f;
        Sentiment = 1f;
        Energy = 1f;
        EatEndTime = 40f;
        SentimentEndTime = 45f;
        EnergyEndTime = 50f;
    }

    public void Update()
    {
        _stateMachine.Execute();
    }



    public override void OnDestroy()
    {
        base.OnDestroy();
    }
}
