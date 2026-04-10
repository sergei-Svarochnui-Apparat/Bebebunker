using UnityEngine;

[CreateAssetMenu(fileName = "NewItemData", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Basic Info")]
    public string itemName;

    [TextArea]
    public string description;

    [Header("Quota")]
    public QuotaSystem.QuotaTheme quotaTheme;

    [Header("Price")]
    public int price = 1;

    [Header("Stack")]
    public bool isStackable = true;
    public int maxStack = 10;

    [Header("Visual")]
    public Sprite icon;

    [Header("World Drop")]
    public GameObject dropPrefab;
}
