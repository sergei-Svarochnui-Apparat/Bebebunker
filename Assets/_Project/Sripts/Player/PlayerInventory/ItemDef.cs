using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item Def")]
public class ItemDef : ScriptableObject
{
    public string id;
    public Sprite icon;

    [Min(1)] public int width  = 1;   // в клетках
    [Min(1)] public int height = 1;   // в клетках
    public bool rotatable = true;
}
