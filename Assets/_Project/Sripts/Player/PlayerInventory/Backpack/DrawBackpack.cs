using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class DrawBackpack
{
    private const float CellSize = 48f;
    private const float Gap = 4f;
    private const float Padding = 6f;

    private UIDocument _doc;
    private VisualElement _root;
    private VisualElement _cellsLayer;
    private VisualElement _itemsLayer;
    private VisualElement _preview;

    private PlayerBackpack _boundBackpack;

    private readonly List<ItemEntry> _items = new();

    private sealed class ItemEntry
    {
        public Valuables def;
        public int x;
        public int y;
        public VisualElement root;
    }

    public VisualElement Root => _root;
    public VisualElement ItemsLayer => _itemsLayer;
    public PlayerBackpack BoundBackpack => _boundBackpack;

    public void Init(UIDocument doc, string rootName, string cellsLayerName, string itemsLayerName)
    {
        _doc = doc;
        if (_doc == null) return;

        var root = _doc.rootVisualElement;
        if (root == null) return;

        _root = root.Q<VisualElement>(rootName);
        if (_root == null) return;

        _cellsLayer = _root.Q<VisualElement>(cellsLayerName);
        _itemsLayer = _root.Q<VisualElement>(itemsLayerName);

        ApplyContainerStyle();
        EnsurePreview();
    }

    public void Bind(PlayerBackpack backpack)
    {
        _boundBackpack = backpack;
    }

    public void RebuildCells(int cols, int rows)
    {
        if (_root == null || _cellsLayer == null) return;

        float width = Padding * 2f + cols * CellSize + Mathf.Max(0, cols - 1) * Gap;
        float height = Padding * 2f + rows * CellSize + Mathf.Max(0, rows - 1) * Gap;

        _root.style.width = width;
        _root.style.height = height;

        _cellsLayer.Clear();

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                var cell = new VisualElement();
                cell.style.position = Position.Absolute;
                cell.style.left = Padding + x * (CellSize + Gap);
                cell.style.top = Padding + y * (CellSize + Gap);
                cell.style.width = CellSize;
                cell.style.height = CellSize;
                cell.style.backgroundColor = new Color(1f, 1f, 1f, 0.05f);
                cell.style.borderTopLeftRadius = 4;
                cell.style.borderTopRightRadius = 4;
                cell.style.borderBottomLeftRadius = 4;
                cell.style.borderBottomRightRadius = 4;
                cell.pickingMode = PickingMode.Ignore;
                _cellsLayer.Add(cell);
            }
        }

        _preview?.BringToFront();
    }

    public void DrawItem(Valuables def, int x, int y)
    {
        if (_itemsLayer == null || def == null) return;

        var itemRoot = new VisualElement();
        itemRoot.style.position = Position.Absolute;
        SetRect(itemRoot, x, y, def.Width, def.Height);

        itemRoot.style.backgroundColor = new Color(0f, 0.9f, 1f, 0.18f);
        itemRoot.style.borderTopLeftRadius = 6;
        itemRoot.style.borderTopRightRadius = 6;
        itemRoot.style.borderBottomLeftRadius = 6;
        itemRoot.style.borderBottomRightRadius = 6;
        itemRoot.pickingMode = PickingMode.Position;

        var img = new Image
        {
            scaleMode = ScaleMode.ScaleToFit,
            pickingMode = PickingMode.Ignore,
            tintColor = Color.white
        };

        img.style.width = Length.Percent(100);
        img.style.height = Length.Percent(100);
        img.style.paddingLeft = 6;
        img.style.paddingRight = 6;
        img.style.paddingTop = 6;
        img.style.paddingBottom = 6;
        img.sprite = def.Icon;

        itemRoot.Add(img);
        _itemsLayer.Add(itemRoot);

        var entry = new ItemEntry
        {
            def = def,
            x = x,
            y = y,
            root = itemRoot
        };

        itemRoot.userData = entry;
        _items.Add(entry);

        _preview?.BringToFront();
    }

    public void ClearView()
    {
        _items.Clear();

        if (_itemsLayer != null)
            _itemsLayer.Clear();

        EnsurePreview();
    }

    public List<PlayerInventory_2.BackpackSavedItem> ExportSaved()
    {
        var result = new List<PlayerInventory_2.BackpackSavedItem>(_items.Count);

        for (int i = 0; i < _items.Count; i++)
        {
            var it = _items[i];
            result.Add(new PlayerInventory_2.BackpackSavedItem
            {
                def = it.def,
                x = it.x,
                y = it.y
            });
        }

        return result;
    }

    public bool TryTakeItemFromTarget(VisualElement target, out PlayerInventory_2.BackpackSavedItem removed)
    {
        removed = default;
        if (_boundBackpack == null || _itemsLayer == null || target == null) return false;

        var current = target;
        while (current != null && current != _itemsLayer)
        {
            if (current.userData is ItemEntry entry)
            {
                _boundBackpack.ClearRectAt(entry.x, entry.y, entry.def.Width, entry.def.Height);

                removed = new PlayerInventory_2.BackpackSavedItem
                {
                    def = entry.def,
                    x = entry.x,
                    y = entry.y
                };

                _items.Remove(entry);
                entry.root.RemoveFromHierarchy();
                return true;
            }

            current = current.parent;
        }

        return false;
    }

    public bool TryPlaceItemAt(Valuables def, int x, int y, out PlayerInventory_2.BackpackSavedItem placed)
    {
        placed = default;
        if (_boundBackpack == null || def == null) return false;
        if (!_boundBackpack.CanPlace(x, y, def.Width, def.Height)) return false;

        _boundBackpack.PlaceRectAt(x, y, def.Width, def.Height);
        DrawItem(def, x, y);

        placed = new PlayerInventory_2.BackpackSavedItem
        {
            def = def,
            x = x,
            y = y
        };

        return true;
    }

    public bool TryPlaceItemAnywhere(Valuables def, out PlayerInventory_2.BackpackSavedItem placed)
    {
        placed = default;
        if (_boundBackpack == null || def == null) return false;

        if (!_boundBackpack.TryFindPlace(def.Width, def.Height, out int x, out int y))
            return false;

        _boundBackpack.PlaceRectAt(x, y, def.Width, def.Height);
        DrawItem(def, x, y);

        placed = new PlayerInventory_2.BackpackSavedItem
        {
            def = def,
            x = x,
            y = y
        };

        return true;
    }

    public bool CanPlaceAt(int x, int y, int w, int h)
    {
        if (_boundBackpack == null) return false;
        return _boundBackpack.CanPlace(x, y, w, h);
    }

    public bool ContainsPanelPoint(Vector2 panelPos)
    {
        if (_root == null) return false;
        if (_root.resolvedStyle.display == DisplayStyle.None) return false;
        return _root.worldBound.Contains(panelPos);
    }

    public bool TryGetCellFromPanelPos(Vector2 panelPos, int itemW, int itemH, out int cellX, out int cellY)
    {
        cellX = -1;
        cellY = -1;

        if (_root == null || _boundBackpack == null) return false;
        if (_root.resolvedStyle.display == DisplayStyle.None) return false;
        if (!_root.worldBound.Contains(panelPos)) return false;

        Vector2 local = _root.WorldToLocal(panelPos);

        float px = local.x - Padding;
        float py = local.y - Padding;

        if (px < 0f || py < 0f)
            return false;

        float step = CellSize + Gap;

        int x = Mathf.FloorToInt(px / step);
        int y = Mathf.FloorToInt(py / step);

        x = Mathf.Clamp(x, 0, Mathf.Max(0, _boundBackpack.Width - itemW));
        y = Mathf.Clamp(y, 0, Mathf.Max(0, _boundBackpack.Height - itemH));

        cellX = x;
        cellY = y;
        return true;
    }

    public void ShowPreview(int x, int y, int w, int h, bool canPlace)
    {
        if (_preview == null) return;

        _preview.style.display = DisplayStyle.Flex;
        SetRect(_preview, x, y, w, h);
        _preview.style.backgroundColor = canPlace
            ? new Color(0f, 1f, 0f, 0.10f)
            : new Color(1f, 0f, 0f, 0.10f);

        _preview.BringToFront();
    }

    public void HidePreview()
    {
        if (_preview == null) return;
        _preview.style.display = DisplayStyle.None;
    }

    private void ApplyContainerStyle()
    {
        if (_root == null) return;

        _root.style.position = Position.Relative;
        _root.style.backgroundColor = new Color(0f, 0f, 0f, 0.28f);
        _root.style.borderTopLeftRadius = 8;
        _root.style.borderTopRightRadius = 8;
        _root.style.borderBottomLeftRadius = 8;
        _root.style.borderBottomRightRadius = 8;
        _root.style.marginTop = 8;
        _root.style.marginBottom = 8;
        _root.style.marginLeft = 8;
        _root.style.marginRight = 8;

        if (_cellsLayer != null)
        {
            _cellsLayer.style.position = Position.Absolute;
            _cellsLayer.style.left = 0;
            _cellsLayer.style.top = 0;
            _cellsLayer.style.right = 0;
            _cellsLayer.style.bottom = 0;
            _cellsLayer.pickingMode = PickingMode.Ignore;
        }

        if (_itemsLayer != null)
        {
            _itemsLayer.style.position = Position.Absolute;
            _itemsLayer.style.left = 0;
            _itemsLayer.style.top = 0;
            _itemsLayer.style.right = 0;
            _itemsLayer.style.bottom = 0;
            _itemsLayer.pickingMode = PickingMode.Position;
        }
    }

    private void EnsurePreview()
    {
        if (_root == null) return;

        if (_preview != null)
            _preview.RemoveFromHierarchy();

        _preview = new VisualElement();
        _preview.style.position = Position.Absolute;
        _preview.style.display = DisplayStyle.None;
        _preview.style.borderTopLeftRadius = 6;
        _preview.style.borderTopRightRadius = 6;
        _preview.style.borderBottomLeftRadius = 6;
        _preview.style.borderBottomRightRadius = 6;
        _preview.pickingMode = PickingMode.Ignore;

        _root.Add(_preview);
        _preview.BringToFront();
    }

    private static void SetRect(VisualElement ve, int x, int y, int w, int h)
    {
        float left = Padding + x * (CellSize + Gap);
        float top = Padding + y * (CellSize + Gap);
        float width = w * CellSize + Mathf.Max(0, w - 1) * Gap;
        float height = h * CellSize + Mathf.Max(0, h - 1) * Gap;

        ve.style.left = left;
        ve.style.top = top;
        ve.style.width = width;
        ve.style.height = height;
    }
}