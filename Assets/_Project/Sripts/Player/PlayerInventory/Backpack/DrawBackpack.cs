using UnityEngine;
using UnityEngine.UIElements;

public class DrawBackpack
{
    private VisualElement _root;
    private VisualElement _cellsRoot;
    private VisualElement _itemsRoot;
    
    private int _cellSize;

    private int _padding;
    
    private PlacedItem _dragItem;
    private bool _isDragging;
    
    private PlayerBackpack _backpack;
    private int _snapTolerancePx  = 4;
    
    private class PlacedItem
    {
        public Valuables def;
        public int x, y;              
        public int startX, startY;    
        public VisualElement ve;
    }
    
    
    public void Init(UIDocument doc, int cellSize = 40, int cellGap = 2, int padding = 6)
    {
        _cellSize = cellSize;
        _padding = padding;
        
            
        var root = doc.rootVisualElement;
        
        _root = root.Q<VisualElement>("backpack-root");
        _cellsRoot = root.Q<VisualElement>("cells");
        _itemsRoot = root.Q<VisualElement>("items-layer");

        if (_root == null) Debug.LogError("UXML: не найден backpack-root");
        if (_cellsRoot == null) Debug.LogError("UXML: не найден cells");
        if (_itemsRoot == null) Debug.LogError("UXML: не найден items-layer");
        
    }
    
    public void RebuildCells(int width, int height)
    {
        if (_root == null || _cellsRoot == null) return;

        _cellsRoot.Clear();
        _itemsRoot.Clear();
        
        _root.style.width = _cellSize * width + _padding * 2 + 2 * (width + 1);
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

        int w = v.Width  * _cellSize + (v.Width  - 1) * m;
        int h = v.Height * _cellSize + (v.Height - 1) * m;
        
        var item = new VisualElement();
        item.AddToClassList("item");
        
        item.style.left = px;
        item.style.top = py;
        item.style.width = w;
        item.style.height = h;
        
        item.style.backgroundImage = new StyleBackground(v.Icon);
        _itemsRoot.Add(item);
        
        var placed = new PlacedItem
        {
            def = v,
            x = x,
            y = y,
            startX = x,
            startY = y,
            ve = item
        };
        MakeDraggable(placed);
    }
    
    public void Bind(PlayerBackpack backpack) => _backpack = backpack;
    
    private void SnapToGrid(PlacedItem item)
    {
        int m = 2;
        int step = _cellSize + m;

        item.ve.style.left = m + item.x * step;
        item.ve.style.top  = m + item.y * step;
    }
    
    private void GetDropCell(Vector2 cursorLocal, Valuables def, out int cellX, out int cellY)
    {
        int m = 2;
        int step = _cellSize + m;

        float itemWpx = def.Width  * _cellSize + (def.Width  - 1) * m;
        float itemHpx = def.Height * _cellSize + (def.Height - 1) * m;

        float topLeftX = cursorLocal.x - itemWpx * 0.5f;
        float topLeftY = cursorLocal.y - itemHpx * 0.5f;

        float gx = (topLeftX - m);
        float gy = (topLeftY - m);
        
        float tol = _snapTolerancePx;
        
        cellX = Mathf.RoundToInt((gx + tol) / step);
        cellY = Mathf.RoundToInt((gy + tol) / step);

        cellX = Mathf.Clamp(cellX, 0, _backpack.Width  - def.Width);
        cellY = Mathf.Clamp(cellY, 0, _backpack.Height - def.Height);
    }
    
    private void MakeDraggable(PlacedItem item)
    {
        item.ve.RegisterCallback<PointerDownEvent>(evt =>
        {
            if (evt.button != 0) return;
            if (_backpack == null) return;

            _dragItem = item;
            _isDragging = true;

            item.startX = item.x;
            item.startY = item.y;
            
            _backpack.ClearRectAt(item.x, item.y, item.def.Width, item.def.Height);

            item.ve.style.position = Position.Absolute;
            
            Vector2 pos = _itemsRoot.WorldToLocal(evt.position);
            float w = item.ve.resolvedStyle.width;
            float h = item.ve.resolvedStyle.height;
            item.ve.style.left = pos.x - w * 0.5f;
            item.ve.style.top  = pos.y - h * 0.5f;

            item.ve.CapturePointer(evt.pointerId);
            evt.StopPropagation();
        });

        item.ve.RegisterCallback<PointerMoveEvent>(evt =>
        {
            if (!_isDragging || _dragItem != item) return;

            Vector2 pos = _itemsRoot.WorldToLocal(evt.position);
            float w = item.ve.resolvedStyle.width;
            float h = item.ve.resolvedStyle.height;

            item.ve.style.left = pos.x - w * 0.5f;
            item.ve.style.top  = pos.y - h * 0.5f;

            evt.StopPropagation();
        });

        item.ve.RegisterCallback<PointerUpEvent>(evt =>
        {
            if (_dragItem != item) return;

            Vector2 pos = _itemsRoot.WorldToLocal(evt.position);
            GetDropCell(pos, item.def, out int dropX, out int dropY);

            bool can = _backpack.CanPlace(dropX, dropY, item.def.Width, item.def.Height);

            if (can)
            {
                _backpack.PlaceRectAt(dropX, dropY, item.def.Width, item.def.Height);
                item.x = dropX;
                item.y = dropY;
            }
            else
            {
                _backpack.PlaceRectAt(item.startX, item.startY, item.def.Width, item.def.Height);
                item.x = item.startX;
                item.y = item.startY;
            }

            SnapToGrid(item);

            _isDragging = false;
            _dragItem = null;

            item.ve.ReleasePointer(evt.pointerId);
            evt.StopPropagation();
        });
    }
    
}
