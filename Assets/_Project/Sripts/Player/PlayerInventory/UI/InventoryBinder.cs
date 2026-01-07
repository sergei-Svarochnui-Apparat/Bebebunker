using System;

public sealed class InventoryBinder
{
    public PlayerInventory Inventory { get; private set; }
    public bool IsBound { get; private set; }

    public bool TryBind(PlayerInventory explicitRef, Action onChanged)
    {
        if (IsBound) return true;

        Inventory = explicitRef ? explicitRef : PlayerInventory.Instance;
        if (Inventory == null) return false;

        Inventory.OnChanged -= onChanged;
        Inventory.OnChanged += onChanged;

        IsBound = true;
        return true;
    }

    public void Unbind(Action onChanged)
    {
        if (!IsBound || Inventory == null) return;
        Inventory.OnChanged -= onChanged;
        IsBound = false;
    }
}