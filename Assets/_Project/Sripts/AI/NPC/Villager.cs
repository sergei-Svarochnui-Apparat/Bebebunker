using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Villager : MonoBehaviour
{
    public VillagerStateMachine stateMachine => _stateMachine;
    public LayerMask VillageLayerMask;
    public float Eat { get; set; }
    public float Sentiment { get; set; }
    public float Energy { get; set; }

    public NavMeshAgent navMeshAgent => _navMeshAgent;
    private VillagerStateMachine _stateMachine;
    protected NavMeshAgent _navMeshAgent;

    [Header("Маршруты NPC")]
    public Transform[] DefDotNpc;
    public Transform EatDot;
    public Transform SentimentDot;
    public Transform[] PointsValuablesNpc;
    
    [Header("Общие маршруты")]
    public Transform BedDot; 
    public Transform Base;
    
    [Header("NeedsParameters")] 
    public float EatEndTime { get; set; }
    public float SentimentEndTime { get; set; }
    public float EnergyEndTime { get; set; }
    
    public Villager()//конструктор
    {
        _stateMachine = new VillagerStateMachine();
    }
    
    protected virtual void TransitionToEnergyLongState()//метод для ивента
    {
        _stateMachine.TransitionTo(_stateMachine.EnergyLongState);
    }
    protected virtual void TransitionToDefState()
    {
        _stateMachine.TransitionTo(_stateMachine.DefaultState);
    }
    protected virtual void InitializeStateMachine()//это сделано для переопределения состояния
    {
        _stateMachine.Init(this, _stateMachine.DefaultState);
    }
    
    public virtual void Start()
    {
        TimeManager.TriggerNightCycle += TransitionToEnergyLongState;
        TimeManager.TriggerMorningCycle += TransitionToDefState;
        Eat = 1f;
        Sentiment = 1f;
        Energy = 1f;
        EatEndTime = 40f;
        SentimentEndTime = 45f;
        EnergyEndTime = 50f;
        if (TryGetComponent(out NavMeshAgent navMesh)) //пытаемся получить NavMesh
            _navMeshAgent = navMesh;

        InitializeStateMachine();
    }

    public virtual void Update()
    {
        _stateMachine.Execute();
    }

    public void OnDestroy()
    {
        TimeManager.TriggerNightCycle -= TransitionToEnergyLongState;
        TimeManager.TriggerMorningCycle -= TransitionToDefState;
    }
}