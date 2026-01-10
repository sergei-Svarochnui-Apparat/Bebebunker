using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Backpack Definition", fileName = "BackpackDefinition")]
public class BackpackDefinition : ItemDef
{
    [SerializeField] GameObject _backpackPrefab;
    public GameObject BackpackPrefab => _backpackPrefab;
}
