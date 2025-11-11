using System;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

public class InventoryGridUI : MonoBehaviour
{
    [Header("Bindings")]
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private string rootName = "inventory-root";
    [SerializeField] private string gridName = "inventory-grid";
    [SerializeField] private string cellsRootName = "cells-root";
    [SerializeField] private string itemsRootName = "items-root";

    [Header("Backpack Source (optional)")]
    [SerializeField] private Backpack backpack; // можно оставить пустым

    [Header("Cell Metrics (px)")]
    [Min(8)]  [SerializeField] private float cellSize = 48f;
    [Min(0f)] [SerializeField] private float gap      = 2f;

    [Header("Style")]
    [SerializeField] private Color cellColor   = new Color(0.12f, 0.13f, 0.15f, 1f);
    [SerializeField] private Color borderColor = new Color(0.28f, 0.30f, 0.33f, 1f);
    [Min(0f)] [SerializeField] private float borderWidth = 1f;
    [SerializeField] private bool showIndices = false;
    [SerializeField] private bool autoRegenerate = true;

    private enum Anchor { TopLeft, Center, TopRight, BottomLeft, BottomRight, CustomOffset }
    [Header("Grid Placement")]
    [SerializeField] private Anchor anchor = Anchor.TopLeft;
    [SerializeField] private Vector2 customOffset = Vector2.zero;

    [Header("Inner Padding (px)")]
    [Min(0f)] [SerializeField] private float padLeft   = 0f;
    [Min(0f)] [SerializeField] private float padTop    = 0f;
    [Min(0f)] [SerializeField] private float padRight  = 0f;
    [Min(0f)] [SerializeField] private float padBottom = 0f;

    public enum Origin { TopLeft, TopRight, BottomLeft, BottomRight }
    [Header("Cell Origin")]
    [SerializeField] private Origin origin = Origin.TopLeft;

    public event Action VisualLayoutChanged;

    private VisualElement root;
    private VisualElement grid;
    private VisualElement cellsRoot;
    private VisualElement itemsRoot;

    private const int fallbackCols = 10;
    private const int fallbackRows = 6;

    private void OnEnable()
    {
        Hook();
        ResolveBackpackAndSubscribe();
        Rebuild();

        if (grid != null)
            grid.RegisterCallback<GeometryChangedEvent>(OnGridGeometryChanged);
    }

    private void OnDisable()
    {
        if (backpack != null) backpack.LayoutChanged -= OnBackpackLayoutChanged;
        if (grid != null) grid.UnregisterCallback<GeometryChangedEvent>(OnGridGeometryChanged);
    }

    private void OnGridGeometryChanged(GeometryChangedEvent e) => VisualLayoutChanged?.Invoke();

    private void OnValidate()
    {
        if (!autoRegenerate || !isActiveAndEnabled) return;
        Hook();
        ResolveBackpackAndSubscribe();
        Rebuild();
    }

    public bool EnsureReady()
    {
        Hook();
        EnsureLayers();
        return root != null && grid != null && itemsRoot != null;
    }

    private void Hook()
    {
        if (uiDocument == null) uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null) return;

        var rv = uiDocument.rootVisualElement;
        if (rv == null) return;

        root = rv.Q<VisualElement>(rootName);
        if (root == null)
        {
            root = new VisualElement { name = rootName };
            root.style.position = Position.Relative;
            root.style.width  = Length.Percent(100);
            root.style.height = Length.Percent(100);
            root.style.flexDirection = FlexDirection.Row;
            root.style.justifyContent = Justify.FlexStart;
            root.style.alignItems     = Align.FlexStart;
            rv.Add(root);
        }

        grid = root.Q<VisualElement>(gridName);
        if (grid == null)
        {
            grid = new VisualElement { name = gridName };
            grid.style.position = Position.Relative;
            grid.style.overflow = Overflow.Visible;
            root.Add(grid);
        }

        EnsureLayers();
    }

    private void ResolveBackpackAndSubscribe()
    {
        if (backpack == null) backpack = Backpack.Instance;
        if (backpack == null) backpack = Object.FindObjectOfType<Backpack>(true);

        if (backpack != null)
        {
            backpack.LayoutChanged -= OnBackpackLayoutChanged;
            backpack.LayoutChanged += OnBackpackLayoutChanged;
        }
    }

    private void OnBackpackLayoutChanged() => Rebuild();

    private void EnsureLayers()
    {
        // оба слоя — абсолютом в (0,0) на весь grid
        cellsRoot = grid?.Q<VisualElement>(cellsRootName);
        if (grid != null && cellsRoot == null)
        {
            cellsRoot = new VisualElement { name = cellsRootName };
            cellsRoot.style.position = Position.Absolute;
            cellsRoot.style.left = 0; cellsRoot.style.top = 0;
            cellsRoot.style.width  = Length.Percent(100);
            cellsRoot.style.height = Length.Percent(100);
            grid.Add(cellsRoot);
        }

        itemsRoot = grid?.Q<VisualElement>(itemsRootName);
        if (grid != null && itemsRoot == null)
        {
            itemsRoot = new VisualElement { name = itemsRootName };
            itemsRoot.style.position = Position.Absolute;
            itemsRoot.style.left = 0; itemsRoot.style.top = 0;
            itemsRoot.style.width  = Length.Percent(100);
            itemsRoot.style.height = Length.Percent(100);
            grid.Add(itemsRoot);
        }
    }

    [ContextMenu("Rebuild Grid")]
    public void Rebuild()
    {
        if (root == null || grid == null) { Hook(); if (root == null || grid == null) return; }
        EnsureLayers();

        int cols = Columns;
        int rws  = Rows;

        float cellAreaW = cols * cellSize + (cols - 1) * gap;
        float cellAreaH = rws  * cellSize + (rws  - 1) * gap;
        float gridW = padLeft + cellAreaW + padRight;
        float gridH = padTop  + cellAreaH + padBottom;

        grid.style.width  = gridW;
        grid.style.height = gridH;

        ApplyAnchorLayout();

        cellsRoot.Clear();

        for (int r = 0; r < rws; r++)
        for (int c = 0; c < cols; c++)
        {
            var cell = new VisualElement { name = $"cell_{r}_{c}" };
            PlaceInLayer(cell, cellsRoot, c, r, 1, 1);

            cell.style.backgroundColor = cellColor;
            cell.style.borderLeftWidth = cell.style.borderTopWidth =
            cell.style.borderRightWidth = cell.style.borderBottomWidth = borderWidth;
            cell.style.borderLeftColor = cell.style.borderTopColor =
            cell.style.borderRightColor = cell.style.borderBottomColor = borderColor;

            if (showIndices)
            {
                var label = new Label($"{c},{r}");
                label.style.unityTextAlign = TextAnchor.MiddleCenter;
                label.style.fontSize = 10;
                label.style.color = Color.gray;
                label.style.width  = Length.Percent(100);
                label.style.height = Length.Percent(100);
                cell.Add(label);
            }

            cellsRoot.Add(cell);
        }

        VisualLayoutChanged?.Invoke();
    }

    private void ApplyAnchorLayout()
    {
        root.style.justifyContent = Justify.FlexStart;
        root.style.alignItems     = Align.FlexStart;
        grid.style.marginLeft = 0; grid.style.marginTop = 0;

        switch (anchor)
        {
            case Anchor.Center:       root.style.justifyContent = Justify.Center;    root.style.alignItems = Align.Center; break;
            case Anchor.TopRight:     root.style.justifyContent = Justify.FlexEnd;   root.style.alignItems = Align.FlexStart; break;
            case Anchor.BottomLeft:   root.style.justifyContent = Justify.FlexStart; root.style.alignItems = Align.FlexEnd; break;
            case Anchor.BottomRight:  root.style.justifyContent = Justify.FlexEnd;   root.style.alignItems = Align.FlexEnd; break;
            case Anchor.CustomOffset: root.style.justifyContent = Justify.FlexStart; root.style.alignItems = Align.FlexStart;
                                       grid.style.marginLeft = customOffset.x; grid.style.marginTop = customOffset.y;   break;
            case Anchor.TopLeft: default: break;
        }
    }

    private void RemapByOrigin(int colIn, int rowIn, out int colOut, out int rowOut)
    {
        int cols = Columns, rws = Rows;
        switch (origin)
        {
            case Origin.TopLeft:      colOut = colIn;                 rowOut = rowIn;              break;
            case Origin.TopRight:     colOut = (cols - 1) - colIn;    rowOut = rowIn;              break;
            case Origin.BottomLeft:   colOut = colIn;                 rowOut = (rws - 1) - rowIn;  break;
            case Origin.BottomRight:  colOut = (cols - 1) - colIn;    rowOut = (rws - 1) - rowIn;  break;
            default:                  colOut = colIn;                 rowOut = rowIn;              break;
        }
    }

    public Vector2 CellTopLeft(int col, int row)
    {
        RemapByOrigin(col, row, out int c, out int r);
        float x = padLeft + c * (cellSize + gap);
        float y = padTop  + r * (cellSize + gap);
        return new Vector2(x, y);
    }

    public Rect CellRect(int col, int row, int w = 1, int h = 1)
    {
        var tl = CellTopLeft(col, row);
        float width  = w * cellSize + (w - 1) * gap;
        float height = h * cellSize + (h - 1) * gap;
        return new Rect(tl, new Vector2(width, height));
    }

    public void PlaceElement(VisualElement ve, int col, int row, int w = 1, int h = 1)
        => PlaceInLayer(ve, itemsRoot ?? grid, col, row, w, h);

    public void PlaceInLayer(VisualElement ve, VisualElement layer, int col, int row, int w = 1, int h = 1)
    {
        var r = CellRect(col, row, w, h);
        ve.style.position = Position.Absolute;
        ve.style.left   = r.x;
        ve.style.top    = r.y;
        ve.style.width  = r.width;
        ve.style.height = r.height;
    }

    public int Columns => backpack != null ? Mathf.Max(1, backpack.columns) : fallbackCols;
    public int Rows    => backpack != null ? Mathf.Max(1, backpack.rows)    : fallbackRows;

    public float CellSize => cellSize;
    public float Gap      => gap;
    public VisualElement ItemsRoot => itemsRoot;

    public Vector2Int LocalPointToCell(Vector2 localPos)
    {
        int c = Mathf.FloorToInt(Mathf.Max(0, localPos.x - padLeft) / (cellSize + gap));
        int r = Mathf.FloorToInt(Mathf.Max(0, localPos.y - padTop ) / (cellSize + gap));
        c = Mathf.Clamp(c, 0, Columns - 1);
        r = Mathf.Clamp(r, 0, Rows    - 1);

        switch (origin)
        {
            case Origin.TopRight:     c = (Columns - 1) - c; break;
            case Origin.BottomLeft:   r = (Rows    - 1) - r; break;
            case Origin.BottomRight:  c = (Columns - 1) - c; r = (Rows - 1) - r; break;
        }
        return new Vector2Int(c, r);
    }
}
