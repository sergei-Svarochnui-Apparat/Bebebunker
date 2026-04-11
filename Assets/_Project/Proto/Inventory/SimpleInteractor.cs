using UnityEngine;

public class SimpleInteractor : AbstractSimpleInteractor
{
    [Header("Inventory Data")]
    [SerializeField] private ItemData itemData;
    [SerializeField] private int amount = 1;
    [SerializeField] private bool disableAfterPickup = true;

    public ItemData ItemData => itemData;
    public int Amount => Mathf.Max(1, amount);

    public override void Select()
    {
    }

    public override void Deselect()
    {
    }

    public override bool Interact()
    {
        var inventory = SimpleGridInventoryUI.Instance;
        if (inventory == null || itemData == null)
            return false;

        var isAdded = inventory.TryAddItem(itemData, Amount);
        if (!isAdded)
            return false;

        if (disableAfterPickup)
            gameObject.SetActive(false);

        return true;
    }
}
