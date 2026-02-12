using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.Serialization;
using Random = System.Random;

public class CollectVillager : Villager                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       
{
    public CollectVillagerStateMachine StateMachineCollVill => _stateMachineCollVill;
    private CollectVillagerStateMachine _stateMachineCollVill; //state machine
    

    public InventoryCollectVillager InventoryCollVil;
    public AISensor _aiSensor;
        
    public Transform[] PointsValuablesNpc;
    
    public CollectVillager()
    {
        _stateMachineCollVill = new CollectVillagerStateMachine();
    }

    protected override void TransitionToEnergyLongState()
    {
        _stateMachineCollVill.TransitionTo(_stateMachineCollVill.EnergyLongCollVillState);
    }

    protected override void TransitionToDefState()
    {
        _stateMachineCollVill.TransitionTo(_stateMachineCollVill.LootState);
    }

    protected override void InitializeStateMachine()
    {
        _stateMachineCollVill.Init(this,_stateMachineCollVill.LootState);
    }

    private void SeeEnemies() //Метод для перехода в visibility
    {
        _stateMachineCollVill.TransitionTo(_stateMachineCollVill.VisibilityVillagerState);
        _aiSensor.isScanning = false;
    }
    public void Awake()
    {
        _aiSensor = GetComponent<AISensor>();
        InventoryCollVil = GetComponent<InventoryCollectVillager>();
    }

    public override void Start()
    {
        _aiSensor.EnemyVision += SeeEnemies;
        base.Start();
    }

    public override void Update()
    {
        _stateMachineCollVill.Execute();
    }

    public void OnDestroy()
    {
        _aiSensor.EnemyVision -= SeeEnemies;
    }
}
