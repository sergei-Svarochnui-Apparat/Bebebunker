using UnityEngine;
using UnityEngine.UIElements;

public class InventoryUIController 
{
    public static InventoryUIController Instance { get; private set; }

    private UIDocument _uiDocument;

    private VisualElement _root;
    private VisualElement _leftLayer;
    private VisualElement _rightLayer;
    private VisualElement _backpackRoot;

    public InventoryUIController(UIDocument uiDocument)
    {
        _uiDocument = uiDocument;
    }

    public void TryInit()
    {
        if (_uiDocument == null) return;

        _root = _uiDocument.rootVisualElement;
        if (_root == null) return;

        _leftLayer = _root.Q<VisualElement>("left-layer");
        _rightLayer = _root.Q<VisualElement>("right-layer");
        _backpackRoot = _root.Q<VisualElement>("backpack-root");
    }

    // --- API ---

    public void ShowLeft(bool show) => SetVisible(_leftLayer, show);
    public void ShowRight(bool show) => SetVisible(_rightLayer, show);
    public void ShowBackpack(bool show) => SetVisible(_backpackRoot, show);
    
    private static void SetVisible(VisualElement ve, bool show)
    {
        if (ve == null) return;
        ve.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
    }


}