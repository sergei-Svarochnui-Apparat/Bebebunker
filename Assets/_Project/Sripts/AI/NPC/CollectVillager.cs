using System;
using UnityEngine;
using System.Collections.Generic;
public class CollectVillager : Villager                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       
{
    [Header("Инвентарь NPC")]
    [SerializeField] private int MaxQuantityIndex = 4; //Сколько items должен быть инвентарь
    [SerializeField] private List<Subject> InventoryNpc;
    [Header("Точка базы")]
    public Transform _dotBase;
    
    private ItemForGroundInteractable _Item;
    private bool _invetory = true;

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
        if (InventoryNpc.Count == 4 && _invetory)
        {
            _stateMachine.TransitionTo(_stateMachine.FoldItemState);
            _invetory = false;
            Debug.Log("инвентарь переполнен");
        }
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
    }
}
