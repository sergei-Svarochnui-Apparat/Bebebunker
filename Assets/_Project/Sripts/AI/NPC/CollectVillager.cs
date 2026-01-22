using System;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.Serialization;
using Random = System.Random;

public class CollectVillager : Villager                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       
{
    public CollectVillagerStateMachine StateMachineCollVill => _stateMachineCollVill;

    [Header("Настройка луча")]
    [SerializeField] private LayerMask _layerMaskEnemy; //Определение врага через слои
    [SerializeField] private Vector3 _startPosition;
    [SerializeField] private Vector3 _dirToPlayer;
    [SerializeField] private float _maxSeeDistance; //max Дистанция на которой НПС видит

    [SerializeField] private float _angle; //Угол обзора нпс
    private float _angleVector; //Угол высчитывания реал лайф
    private float _actualSeeDistance;
    public Transform _transformEssence;
    

    [Header("Инвентарь NPC")]
    [SerializeField] private int MaxQuantityIndex = 5; //Сколько items должен быть инвентарь
    public List<Subject> InventoryNpc;

    public StorageItems StrItems;
    
    public Transform Base;
    public Transform[] PointsValuablesNpc;
    
    private ItemForGroundInteractable _Item;
    private CollectVillagerStateMachine _stateMachineCollVill;
    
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

    public override void Start()
    {
        base.Start();
        InventoryNpc = new List<Subject>();
        //print(MyBedDot);
    }

    public override void Update()
    {
        _stateMachineCollVill.Execute();
        if(VisibilityNpc())
        {
            print("npc видит врага");
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ItemForGroundInteractable Item) && InventoryNpc.Count < MaxQuantityIndex)
        {
            _Item = Item;
            InventoryNpc.Add(_Item._subject);
            Destroy(other.gameObject);
            //print("Item Сработало");
        }
        else
        {
            //print("Item не сработало");
        }
        if (InventoryNpc.Count == MaxQuantityIndex)
        {
            _stateMachineCollVill.TransitionTo(_stateMachineCollVill.FoldItemState);

            Debug.Log("инвентарь переполнен");
        }
    }
    
    bool VisibilityNpc()
    {
        Debug.DrawRay(transform.position,_startPosition, Color.red);
        _dirToPlayer = (_transformEssence.position - this.transform.position).normalized;
        Debug.DrawRay(this.transform.position, _dirToPlayer,Color.forestGreen);
        _angleVector = Vector3.SignedAngle(_startPosition, _dirToPlayer, Vector3.up);
        print(_angleVector);
        if (_angleVector > 0 && _angleVector < _angle) 
            print("Обзор совпал");
        else
            return false;
        // _actualSeeDistance = Vector3.Distance(this.transform.position, _transformEssence.position);
        // print(_actualSeeDistance);
        if (Physics.Raycast(this.transform.position, _dirToPlayer, _maxSeeDistance, _layerMaskEnemy))
            print("Рейкаст");
        else
            return false;
        
        return true;
    }
}
