using UnityEngine;
using UnityEngine.UIElements;

public sealed class UIRefs
{
    public VisualElement LeftWorld { get; private set; }
    public VisualElement LeftInQuota { get; private set; }

    public VisualElement BackpackWindow { get; private set; }
    public VisualElement Grid { get; private set; }
    public VisualElement CellsLayer { get; private set; }
    public VisualElement ItemsLayer { get; private set; }

    public VisualElement WeaponSlot { get; private set; } // NEW

    public bool IsReady { get; private set; }

    public bool TryInit(UIDocument doc)
    {
        if (IsReady) return true;
        if (doc == null) return false;

        var root = doc.rootVisualElement;
        if (root == null) return false;

        LeftWorld   = root.Q<VisualElement>("left-world");
        LeftInQuota = root.Q<VisualElement>("left-inquota");

        WeaponSlot = root.Q<VisualElement>("weapon-slot");

        var rightLayer = root.Q<VisualElement>("right-layer");
        if (rightLayer == null) return false;

        BackpackWindow = rightLayer.Q<VisualElement>("window");
        Grid = rightLayer.Q<VisualElement>("grid");
        if (BackpackWindow == null || Grid == null) return false;

        CellsLayer = Grid.Q<VisualElement>("cells-layer");
        ItemsLayer = Grid.Q<VisualElement>("items-layer");
        if (CellsLayer == null || ItemsLayer == null) return false;

        CellsLayer.pickingMode = PickingMode.Ignore;

        IsReady = true;
        return true;
    }
}