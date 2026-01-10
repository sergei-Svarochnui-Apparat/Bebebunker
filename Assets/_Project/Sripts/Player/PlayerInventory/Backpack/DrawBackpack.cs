using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class DrawBackpack
{
    private static readonly List<DrawBackpack> s_grids = new(8);

    private VisualElement _root;
    private VisualElement _cellsRoot;
    private VisualElement _itemsRoot;

    private int _cellSize;
    private int _padding;

    private PlayerBackpack _backpack;
    private int _snapTolerancePx = 4;


    private PlacedItem _dragItem;
    private bool _isDragging;
    
    private readonly List<PlacedItem> _items = new(32);

    private class PlacedItem
    {
        public Valuables def;

        public int x, y;
        public int startX, startY;

        public DrawBackpack startOwner; 
        public DrawBackpack owner;      

        public VisualElement ve;
    }

    public void Init(
        UIDocument doc,
        string rootName,
        string cellsName,
        string itemsName,
        int cellSize = 40,
        int padding = 6)
    {
        _cellSize = cellSize;
        _padding = padding;

        var root = doc.rootVisualElement;

        _root = root.Q<VisualElement>(rootName);
        _cellsRoot = root.Q<VisualElement>(cellsName);
        _itemsRoot = root.Q<VisualElement>(itemsName);

        if (_root == null) Debug.LogError($"UXML: не найден {rootName}");
        if (_cellsRoot == null) Debug.LogError($"UXML: не найден {cellsName}");
        if (_itemsRoot == null) Debug.LogError($"UXML: не найден {itemsName}");

        if (_root != null)
            _root.style.position = Position.Relative; 

        RegisterGrid(this);
    }

    private static void RegisterGrid(DrawBackpack grid)
    {
        if (grid == null) return;
        if (!s_grids.Contains(grid))
            s_grids.Add(grid);
    }

    private bool IsHit(Vector2 worldPos)
    {
        if (_root == null) return false;
        if (_root.resolvedStyle.display == DisplayStyle.None) return false;
        return _root.worldBound.Contains(worldPos);
    }

    private static DrawBackpack FindGridAt(Vector2 worldPos)
    {
        for (int i = s_grids.Count - 1; i >= 0; i--)
        {
            var g = s_grids[i];
            if (g != null && g.IsHit(worldPos))
                return g;
        }
        return null;
    }

    public void Bind(PlayerBackpack backpack) => _backpack = backpack;

    public void RebuildCells(int width, int height)
    {
        if (_root == null || _cellsRoot == null || _itemsRoot == null) return;

        _cellsRoot.Clear();
        _itemsRoot.Clear();
        _items.Clear();

        _root.style.width  = _cellSize * width  + _padding * 2 + 2 * (width + 1);
        _root.style.height = _cellSize * height + _padding * 2 + 2 * (height + 1);

        int count = width * height;
        for (int i = 0; i < count; i++)
        {
            var cell = new VisualElement();
            cell.AddToClassList("cell");

            cell.style.width = _cellSize;
            cell.style.height = _cellSize;
            cell.style.marginLeft = 2;
            cell.style.marginTop = 2;

            _cellsRoot.Add(cell);
        }
    }

    public void DrawItem(Valuables v, int x, int y)
    {
        if (_itemsRoot == null || v == null || v.Icon == null) return;

        int m = 2;
        int step = _cellSize + m;

        int px = m + x * step;
        int py = m + y * step;

        int w = v.Width * _cellSize + (v.Width - 1) * m;
        int h = v.Height * _cellSize + (v.Height - 1) * m;

        var ve = new VisualElement();
        ve.AddToClassList("item");
        ve.style.left = px;
        ve.style.top = py;
        ve.style.width = w;
        ve.style.height = h;
        ve.style.backgroundImage = new StyleBackground(v.Icon);

        _itemsRoot.Add(ve);

        var placed = new PlacedItem
        {
            def = v,
            x = x,
            y = y,
            startX = x,
            startY = y,
            owner = this,
            ve = ve
        };

        _items.Add(placed);
        MakeDraggable(placed);
    }

    private void SnapToGrid(PlacedItem item)
    {
        int m = 2;
        int step = _cellSize + m;

        item.ve.style.left = m + item.x * step;
        item.ve.style.top  = m + item.y * step;
    }

    private void GetDropCell(Vector2 cursorLocal, Valuables def, PlayerBackpack backpack, out int cellX, out int cellY)
    {
        int m = 2;
        int step = _cellSize + m;

        float itemWpx = def.Width * _cellSize + (def.Width - 1) * m;
        float itemHpx = def.Height * _cellSize + (def.Height - 1) * m;

        float topLeftX = cursorLocal.x - itemWpx * 0.5f;
        float topLeftY = cursorLocal.y - itemHpx * 0.5f;

        float gx = (topLeftX - m);
        float gy = (topLeftY - m);

        float tol = _snapTolerancePx;

        cellX = Mathf.RoundToInt((gx + tol) / step);
        cellY = Mathf.RoundToInt((gy + tol) / step);

        cellX = Mathf.Clamp(cellX, 0, backpack.Width - def.Width);
        cellY = Mathf.Clamp(cellY, 0, backpack.Height - def.Height);
    }

    private void MakeDraggable(PlacedItem item)
    {

        item.ve.RegisterCallback<PointerDownEvent>(evt =>
        {
            if (evt.button != 0) return;

            var grid = item.owner;
            if (grid == null || grid._backpack == null) return;
            if (grid._isDragging) return;

            grid._dragItem = item;
            grid._isDragging = true;

            item.startX = item.x;
            item.startY = item.y;
            item.startOwner = grid;
            
            grid._backpack.ClearRectAt(item.x, item.y, item.def.Width, item.def.Height);
            
            item.ve.style.position = Position.Absolute;

            Vector2 pos = grid._itemsRoot.WorldToLocal(evt.position);
            float w = item.ve.resolvedStyle.width;
            float h = item.ve.resolvedStyle.height;
            item.ve.style.left = pos.x - w * 0.5f;
            item.ve.style.top  = pos.y - h * 0.5f;

            item.ve.CapturePointer(evt.pointerId);
            evt.StopPropagation();
        });

        item.ve.RegisterCallback<PointerMoveEvent>(evt =>
        {
            var grid = item.owner;
            if (grid == null) return;
            if (!grid._isDragging || grid._dragItem != item) return;

            Vector2 pos = grid._itemsRoot.WorldToLocal(evt.position);
            float w = item.ve.resolvedStyle.width;
            float h = item.ve.resolvedStyle.height;

            item.ve.style.left = pos.x - w * 0.5f;
            item.ve.style.top  = pos.y - h * 0.5f;

            evt.StopPropagation();
        });

        item.ve.RegisterCallback<PointerUpEvent>(evt =>
        {
            var source = item.startOwner;      
            var sourceModel = source?._backpack;

            if (source == null || sourceModel == null)
                return;

            if (!source._isDragging || source._dragItem != item)
                return;
            
            var target = FindGridAt(evt.position);
            
            if (target == null || target._backpack == null || target._root.resolvedStyle.display == DisplayStyle.None)
            {
                sourceModel.PlaceRectAt(item.startX, item.startY, item.def.Width, item.def.Height);
                item.x = item.startX;
                item.y = item.startY;
                
                item.owner = source;

                source.SnapToGrid(item);

                source._isDragging = false;
                source._dragItem = null;

                item.ve.ReleasePointer(evt.pointerId);
                evt.StopPropagation();
                return;
            }
            
            Vector2 targetLocal = target._itemsRoot.WorldToLocal(evt.position);
            target.GetDropCell(targetLocal, item.def, target._backpack, out int dropX, out int dropY);

            bool canPlace = target._backpack.CanPlace(dropX, dropY, item.def.Width, item.def.Height);

            if (!canPlace)
            {
                sourceModel.PlaceRectAt(item.startX, item.startY, item.def.Width, item.def.Height);
                item.x = item.startX;
                item.y = item.startY;

                item.owner = source;
                source.SnapToGrid(item);
            }
            else
            {
                target._backpack.PlaceRectAt(dropX, dropY, item.def.Width, item.def.Height);
                
                if (target != source)
                {
                    source._items.Remove(item);
                    target._items.Add(item);

                    item.owner = target;

                    item.ve.RemoveFromHierarchy();
                    target._itemsRoot.Add(item.ve);
                }

                item.x = dropX;
                item.y = dropY;

                target.SnapToGrid(item);
            }
            
            source._isDragging = false;
            source._dragItem = null;

            item.ve.ReleasePointer(evt.pointerId);
            evt.StopPropagation();
        });
    }
    
    public void ClearView()
    {
        _itemsRoot?.Clear();
        _items.Clear();
        _dragItem = null;
        _isDragging = false;
    }
    
    public List<PlayerInventory_2.BackpackSavedItem> ExportSaved()
    {
        var list = new List<PlayerInventory_2.BackpackSavedItem>(_items.Count);
        for (int i = 0; i < _items.Count; i++)
        {
            var it = _items[i];
            list.Add(new PlayerInventory_2.BackpackSavedItem
            {
                def = it.def,
                x = it.x,
                y = it.y
            });
        }
        return list;
    }
}
