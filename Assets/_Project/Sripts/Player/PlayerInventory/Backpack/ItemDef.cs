using UnityEngine;

public abstract class ItemDef : ScriptableObject
{
    [Header("UI")]
    [SerializeField] private Sprite icon;

    [Header("Grid size")]
    [Min(1)][SerializeField] private int width = 6;
    [Min(1)][SerializeField] private int height = 3;

    public Sprite Icon => icon;
    public int Width => width;
    public int Height => height;
}
