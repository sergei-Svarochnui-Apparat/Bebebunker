using System;
using UnityEngine;
using System.Collections.Generic;
public class CollectVillager : Villager                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       
{
    public CollectVillagerStateMachine StateMachine => _stateMachine;
    [Header("Инвентарь NPC")]
    [SerializeField] private int MaxQuantityIndex = 4; //Сколько items должен быть инвентарь
    [SerializeField] private List<Subject> InventoryNpc;

    public Transform MyBase;
    private ItemForGroundInteractable _Item;
    
    private CollectVillagerStateMachine _stateMachine;
    public CollectVillager()
    {
        _stateMachine = new CollectVillagerStateMachine();
    }
    protected override void InitializeStateMachine()
    {
        _stateMachine.Init(this,_stateMachine.LootState);
    }

    public override void Start()
    {
        base.Start();
        InventoryNpc = new List<Subject>();
    }

    public override void Update()
    {
        base.Update();
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ItemForGroundInteractable Item) && InventoryNpc.Count <= MaxQuantityIndex)
        {
            _Item = Item;
            InventoryNpc.Add(_Item._subject);
            Destroy(other.gameObject);
            print("Item Сработало");
        }
        else
        {
            print("Item не сработало");
        }
        //if (other.TryGetComponent(out ))
        if (InventoryNpc.Count == MaxQuantityIndex)
        {
            _stateMachine.TransitionTo(_stateMachine.FoldItemState);

            Debug.Log("инвентарь переполнен");
        }
    }
}
