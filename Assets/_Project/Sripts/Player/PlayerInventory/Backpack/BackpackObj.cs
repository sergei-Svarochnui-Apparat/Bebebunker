using System.Collections.Generic;
using UnityEngine;

public class BackpackObj : PressInteractor
{
    private List<PlayerInventory_2.BackpackSavedItem> _equippedBackpackItems = new();
    
    public override void InteractTap()
    {
        if (item is BackpackDefinition backpack)
            PlayerInventory_2.Instance.PickupWorldBackpack(backpack, GetList());
                
        Destroy(gameObject);
    }

    public void UpdateList(List<PlayerInventory_2.BackpackSavedItem> list)
    {
        _equippedBackpackItems.Clear();
        if (list == null) return;

        _equippedBackpackItems.AddRange(list);
        
    }

    public List<PlayerInventory_2.BackpackSavedItem> GetList()
    {
        return new List<PlayerInventory_2.BackpackSavedItem>(_equippedBackpackItems);
    }
}
