using System;
using UnityEngine;
using System.Collections.Generic;
public class CollectVillager : Villager                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       
{
    public CollectVillagerStateMachine StateMachineCollVill => _stateMachineCollVill;
    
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
}
