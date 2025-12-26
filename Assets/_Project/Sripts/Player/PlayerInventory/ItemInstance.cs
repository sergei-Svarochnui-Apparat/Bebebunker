using UnityEngine;

public class ItemInstance
{
    private static int _nextId = 0;
    
    public int Id { get; }
    public ItemDefinition Def { get; }
    
    public ItemInstance(ItemDefinition def)
    {
        Id = ++_nextId;
        Def = def;
    }
}
