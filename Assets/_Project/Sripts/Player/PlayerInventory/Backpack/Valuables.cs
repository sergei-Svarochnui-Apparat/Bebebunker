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
public class Valuables : ScriptableObject
{
    [Header("UI")]
    [SerializeField] private Sprite icon;

    [Header("Grid Size")]
    [Min(1)][SerializeField] private int width = 1;
    [Min(1)][SerializeField] private int height = 1;

    [Header("Type")]
    [SerializeField] private ItemType type;

    public Sprite Icon => icon;
    public int Width => width;
    public int Height => height;
    public ItemType Type => type;
}
