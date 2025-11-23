using System;
using UnityEngine;
using System.Collections.Generic;
public class ScoutVillger : Villager
{
    public List<Subject> InventoryNpc;
    private ItemForGroundInteractable _Item;
    public override void Start()
    {
        base.Start();
        InventoryNpc = new List<Subject>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ItemForGroundInteractable Item))
        {
            _Item = Item;
            InventoryNpc.Add(_Item._subject);
            Destroy(other.gameObject);
            print("Сработало");  
        }
        else
        {
            print("Не сработало");
        }
    }
}
