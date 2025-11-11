public class ItemInstance 
{
    public ItemDef def;
    public int x, y;        
    public bool rotated;

    public int W => rotated ? def.height : def.width;
    public int H => rotated ? def.width  : def.height;
}
