using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class Backpack : MonoBehaviour
{
    public static Backpack Instance { get; private set; }

    [Header("Grid (cells)")]
    [Min(1)] public int columns = 10;
    [Min(1)] public int rows    = 6;

    private ItemInstance[,] occupied;
    public readonly List<ItemInstance> items = new();

    public event Action Changed;
    public event Action LayoutChanged;

    private int _prevColumns;
    private int _prevRows;

    private void OnEnable()
    {
        if (Instance != null && Instance != this) return;
        Instance = this;

        if (Application.isPlaying)
        {
            columns = Mathf.Max(1, columns);
            rows    = Mathf.Max(1, rows);
            if (occupied == null || occupied.GetLength(0) != columns || occupied.GetLength(1) != rows)
                occupied = new ItemInstance[columns, rows];

            LayoutChanged?.Invoke();
        }

        _prevColumns = columns;
        _prevRows    = rows;
    }

    private void Awake()
    {
        if (Application.isPlaying)
            DontDestroyOnLoad(gameObject);
    }

    private void OnValidate()
    {
        columns = Mathf.Max(1, columns);
        rows    = Mathf.Max(1, rows);

        if (_prevColumns != columns || _prevRows != rows)
        {
            _prevColumns = columns;
            _prevRows    = rows;

            if (Application.isPlaying)
            {
                occupied = new ItemInstance[columns, rows];
                items.Clear();
            }

            LayoutChanged?.Invoke();
        }
    }

    // ========== API ==========
    public bool TryAdd(ItemDef def, out ItemInstance placed)
    {
        EnsureRuntimeGrid();

        int passes = def.rotatable ? 2 : 1;
        for (int pass = 0; pass < passes; pass++)
        {
            bool rotated = (pass == 1);
            int w = rotated ? def.height : def.width;
            int h = rotated ? def.width  : def.height;

            for (int r = 0; r <= rows - h; r++)
            for (int c = 0; c <= columns - w; c++)
            {
                if (CanPlace(c, r, w, h))
                {
                    var inst = new ItemInstance { def = def, x = c, y = r, rotated = rotated };
                    Place(inst);
                    placed = inst;
                    Changed?.Invoke();
                    return true;
                }
            }
        }

        placed = null;
        return false;
    }

    public void Remove(ItemInstance inst)
    {
        EnsureRuntimeGrid();

        for (int yy = 0; yy < inst.H; yy++)
            for (int xx = 0; xx < inst.W; xx++)
                if (InBounds(inst.x + xx, inst.y + yy) && occupied[inst.x + xx, inst.y + yy] == inst)
                    occupied[inst.x + xx, inst.y + yy] = null;

        items.Remove(inst);
        Changed?.Invoke();
    }

    /// Начало перетаскивания: освобождаем занятые предметом клетки.
    public void FreeCellsForDrag(ItemInstance inst)
    {
        EnsureRuntimeGrid();
        for (int yy = 0; yy < inst.H; yy++)
            for (int xx = 0; xx < inst.W; xx++)
                if (InBounds(inst.x + xx, inst.y + yy) && occupied[inst.x + xx, inst.y + yy] == inst)
                    occupied[inst.x + xx, inst.y + yy] = null;
    }

    public bool CanPlaceRect(int x, int y, int w, int h) => CanPlace(x, y, w, h);

    public bool TryPlaceAt(ItemInstance inst, int newX, int newY)
    {
        EnsureRuntimeGrid();
        if (!CanPlace(newX, newY, inst.W, inst.H)) return false;

        inst.x = newX; inst.y = newY;
        Place(inst);
        Changed?.Invoke();
        return true;
    }

    /// Поворот на месте (если влезает), иначе откат.
    public bool TryRotate(ItemInstance inst)
    {
        if (inst == null || inst.def == null || !inst.def.rotatable) return false;

        EnsureRuntimeGrid();
        int x = inst.x, y = inst.y;

        // освободим текущие клетки
        FreeCellsForDrag(inst);

        inst.rotated = !inst.rotated;

        if (CanPlace(x, y, inst.W, inst.H))
        {
            inst.x = x; inst.y = y;
            Place(inst);
            Changed?.Invoke();
            return true;
        }

        // откат
        inst.rotated = !inst.rotated;
        inst.x = x; inst.y = y;
        Place(inst);
        return false;
    }

    public void SetGridSize(int cols, int rows)
    {
        cols = Mathf.Max(1, cols);
        rows = Mathf.Max(1, rows);
        if (cols == columns && rows == this.rows) return;

        columns = cols;
        this.rows = rows;

        if (Application.isPlaying)
        {
            occupied = new ItemInstance[columns, rows];
            items.Clear();
        }

        LayoutChanged?.Invoke();
        Changed?.Invoke();
    }

    // ========== внутреннее ==========
    private void EnsureRuntimeGrid()
    {
        if (!Application.isPlaying) return;
        if (occupied == null || occupied.GetLength(0) != columns || occupied.GetLength(1) != rows)
            occupied = new ItemInstance[columns, rows];
    }

    private void Place(ItemInstance inst)
    {
        if (!items.Contains(inst)) items.Add(inst);
        for (int yy = 0; yy < inst.H; yy++)
            for (int xx = 0; xx < inst.W; xx++)
                occupied[inst.x + xx, inst.y + yy] = inst;
    }

    private bool CanPlace(int x, int y, int w, int h)
    {
        if (x < 0 || y < 0 || x + w > columns || y + h > rows) return false;
        if (!Application.isPlaying || occupied == null) return true;

        for (int yy = 0; yy < h; yy++)
            for (int xx = 0; xx < w; xx++)
                if (occupied[x + xx, y + yy] != null) return false;

        return true;
    }

    private bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < columns && y < rows;
}
