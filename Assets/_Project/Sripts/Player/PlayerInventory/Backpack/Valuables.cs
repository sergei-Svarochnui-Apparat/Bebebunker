using UnityEngine;

public enum ItemType
{
    LowCostValuable = 0,
    HighCostValuable = 1,
    Ammo = 2,
    Meds = 3,
    Weapon = 4
}


[CreateAssetMenu(menuName = "Inventory/Valuables", fileName = "Valuables")]
public class Valuables : ItemDef
{
    [Header("Type")]
    [SerializeField] private ItemType type;
    
    public ItemType Type => type;
}
