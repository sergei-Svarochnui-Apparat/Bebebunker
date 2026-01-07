public sealed class SingleSlot
{
    private readonly IItemRule _rule;

    public ItemInstance Item { get; private set; }
    public bool HasItem => Item != null;

    public SingleSlot(IItemRule rule)
    {
        _rule = rule;
    }

    public bool CanAccept(ItemInstance item) => _rule != null && _rule.CanAccept(item);

    public bool TryPut(ItemInstance item)
    {
        if (HasItem) return false;
        if (!CanAccept(item)) return false;
        Item = item;
        return true;
    }

    public ItemInstance Take()
    {
        var it = Item;
        Item = null;
        return it;
    }

    public bool TrySwap(ItemInstance item, out ItemInstance swappedOut)
    {
        swappedOut = null;
        if (!CanAccept(item)) return false;

        swappedOut = Item;
        Item = item;
        return true;
    }
}