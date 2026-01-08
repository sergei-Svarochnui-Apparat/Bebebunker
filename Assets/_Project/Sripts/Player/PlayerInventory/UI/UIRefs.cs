using UnityEngine;
using UnityEngine.UIElements;

public sealed class UIRefs
{
    public VisualElement Root { get; private set; }

    public VisualElement LeftWorld { get; private set; }
    public VisualElement LeftInQuota { get; private set; }

    public VisualElement BackpackWindow { get; private set; }
    public VisualElement Grid { get; private set; }
    public VisualElement CellsLayer { get; private set; }
    public VisualElement ItemsLayer { get; private set; }

    public bool IsReady { get; private set; }

    public bool TryInit(UIDocument doc)
    {
        if (IsReady) return true;
        if (doc == null) return false;

        Root = doc.rootVisualElement;
        if (Root == null) return false;

        LeftWorld   = Root.Q<VisualElement>("left-world");
        LeftInQuota = Root.Q<VisualElement>("left-inquota");

        var rightLayer = Root.Q<VisualElement>("right-layer");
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