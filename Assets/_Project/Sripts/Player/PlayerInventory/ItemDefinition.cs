using UnityEngine;

[CreateAssetMenu(menuName = "Items/Item Definition", fileName = "ItemDefinition")]
public class ItemDefinition : ScriptableObject
{
    public string itemName = "Item";
    public Sprite icon;

    [Min(1)] public int width = 1;
    [Min(1)] public int height = 1;

    public ItemKind kind = ItemKind.Weapon;
}