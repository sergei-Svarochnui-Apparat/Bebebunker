using UnityEngine;

public class PressInteractor : AbstractInteractor
{
    [Header("UI Prompt")]
    [SerializeField] private Billboard _billboard;
    [SerializeField] private ItemDefinition itemPrefab;

    private void Awake() => Deselect();

    public override void Select()
    {
        if (_billboard)
        {
            _billboard.enabled = true;  
            _billboard.Visible(); 
        }
    }

    public override void Deselect()
    {
        if (_billboard)
        {
            _billboard.Invisible(); 
            _billboard.enabled = false; 
        }
    }

    public override void InteractTap()
    {
        var inv = PlayerInventory.Instance;
        if (inv == null || itemPrefab == null) return;

        if (inv.TryAdd(itemPrefab, out var pos, out var reason))
        {
            Debug.Log($"Picked up {itemPrefab.itemName} -> placed at {pos}");
        }
        else
        {
            Debug.LogWarning($"Can't pick up {itemPrefab.itemName}: {reason}");
        }
    }
}