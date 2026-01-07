public sealed class ItemKindRule : IItemRule
{
    private readonly ItemKind _kind;
    public ItemKindRule(ItemKind kind) => _kind = kind;

    public bool CanAccept(ItemInstance item)
    {
        return item != null && item.Def != null && item.Def.kind == _kind;
    }
}