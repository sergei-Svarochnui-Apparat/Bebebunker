using System;

public sealed class InventoryBinder
{
    public PlayerInventory Inventory { get; private set; }
    public bool IsBound { get; private set; }

    public bool TryBind(PlayerInventory explicitRef, Action onChanged)
    {
        var desired = explicitRef ? explicitRef : PlayerInventory.Instance;
        if (desired == null) return false;

        if (IsBound && Inventory == desired)
            return true;

        if (IsBound && Inventory != null)
            Inventory.OnChanged -= onChanged;

        Inventory = desired;

        Inventory.OnChanged -= onChanged;
        Inventory.OnChanged += onChanged;

        IsBound = true;
        return true;
    }

    public void Unbind(Action onChanged)
    {
        if (!IsBound || Inventory == null) return;

        Inventory.OnChanged -= onChanged;
        Inventory = null;
        IsBound = false;
    }
}