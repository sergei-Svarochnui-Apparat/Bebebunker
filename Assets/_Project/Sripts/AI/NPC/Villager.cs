using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Villager : MonoBehaviour //Хранить маршруты
{
    public VillagerStateMachine stateMachine => _stateMachine; 
    public LayerMask VillageLayerMask;
    public float Eat { get; set;}
    public float Sentiment { get; set; }
    public float Energy { get; set; }

    public NavMeshAgent navMeshAgent => _navMeshAgent;
    private VillagerStateMachine _stateMachine;
    private NavMeshAgent _navMeshAgent;

    public Transform[] _targetNpc;
    public int _targetNpcIndex = 0;
    public static Action TriggerNPCGoHome;

    [Header("NeedsParameters")]
    public float EatEndTime { get; set; }
    public float SentimentEndTime { get; set; }
    public float EnergyEndTime { get; set; }
    
    Villager()
    {
        _stateMachine = new VillagerStateMachine();
    }
    
    void Start()
    {

        Eat = 1f;
        Sentiment = 1f;
        Energy = 1f;
        EatEndTime = 40f;
        SentimentEndTime = 45f;
        EnergyEndTime = 50f;
        if (TryGetComponent(out NavMeshAgent navMesh)) //пытаемся получить NavMesh
            _navMeshAgent = navMesh; //Получаем 
        
        _stateMachine.Init(this, _stateMachine.DefaultState);

    }

    void Update()
    {
        _stateMachine.Execute();
    }

}
