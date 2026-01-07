using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Backpack
{
    private readonly int _width;
    private readonly int _height;

    private readonly int[,] _grid;     // debug (можно убрать позже)
    private readonly uint[] _rowMask;  // occupancy per row

    private readonly Dictionary<int, ItemInstance> _items = new();
    private readonly Dictionary<int, Placement> _placements = new();

    private struct Placement
    {
        public int col;
        public int row;
        public int w;
        public int h;
        public uint rowBitMaskShifted;
    }

    public enum AddFailReason
    {
        None,
        NullItem,
        AlreadyInside,
        TooLarge,
        NoSpace
    }

    public readonly struct ItemView
    {
        public readonly int id;
        public readonly ItemDefinition def;
        public readonly int col, row, w, h;

        public ItemView(int id, ItemDefinition def, int col, int row, int w, int h)
        {
            this.id = id;
            this.def = def;
            this.col = col;
            this.row = row;
            this.w = w;
            this.h = h;
        }
    }

    public int Width => _width;
    public int Height => _height;

    public Backpack(int width, int height)
    {
        _width = Mathf.Clamp(width, 1, 32);
        _height = Mathf.Max(1, height);

        _grid = new int[_height, _width];
        _rowMask = new uint[_height];
    }

    public void FillItemViews(List<ItemView> buffer)
    {
        buffer.Clear();
        buffer.Capacity = Mathf.Max(buffer.Capacity, _placements.Count);

        foreach (var kv in _placements)
        {
            int id = kv.Key;
            var p = kv.Value;

            if (_items.TryGetValue(id, out var item) && item.Def != null)
                buffer.Add(new ItemView(id, item.Def, p.col, p.row, p.w, p.h));
        }
    }

    // ===== Add by scanning free spot =====
    public bool TryAdd(ItemInstance item, out Vector2Int placeAt, out AddFailReason reason)
    {
        placeAt = default;
        reason = AddFailReason.None;

        if (item == null || item.Def == null)
        {
            reason = AddFailReason.NullItem;
            return false;
        }

        if (_items.ContainsKey(item.Id))
        {
            reason = AddFailReason.AlreadyInside;
            return false;
        }

        int w = Mathf.Max(1, item.Def.width);
        int h = Mathf.Max(1, item.Def.height);

        if (w > _width || h > _height)
        {
            reason = AddFailReason.TooLarge;
            return false;
        }

        uint baseMask = (w == 32) ? 0xFFFFFFFFu : ((1u << w) - 1u);

        int maxRow = _height - h;
        int maxCol = _width - w;

        for (int row = 0; row <= maxRow; row++)
        {
            for (int col = 0; col <= maxCol; col++)
            {
                if (IsCellOccupiedFast(col, row)) continue;

                uint shiftedMask = baseMask << col;

                if (CanPlaceAtFast(row, h, shiftedMask))
                {
                    PlaceAt(item, col, row, w, h, shiftedMask);
                    placeAt = new Vector2Int(col, row);
                    return true;
                }
            }
        }

        reason = AddFailReason.NoSpace;
        return false;
    }

    // ===== Remove by id =====
    public bool RemoveById(int itemId)
    {
        if (!_placements.TryGetValue(itemId, out var p)) return false;

        ClearPlacement(p);

        _items.Remove(itemId);
        _placements.Remove(itemId);
        return true;
    }

    // ===== Extract (for drag) =====
    public bool TryExtract(int itemId, out ItemInstance item, out ItemView view)
    {
        item = null;
        view = default;

        if (!_placements.TryGetValue(itemId, out var p)) return false;
        if (!_items.TryGetValue(itemId, out item) || item.Def == null) return false;

        view = new ItemView(itemId, item.Def, p.col, p.row, p.w, p.h);

        ClearPlacement(p);

        _items.Remove(itemId);
        _placements.Remove(itemId);
        return true;
    }

    // ===== Place at exact coords (for drag drop) =====
    public bool TryPlaceAt(ItemInstance item, int col, int row, out AddFailReason reason)
    {
        reason = AddFailReason.None;

        if (item == null || item.Def == null)
        {
            reason = AddFailReason.NullItem;
            return false;
        }

        if (_items.ContainsKey(item.Id))
        {
            reason = AddFailReason.AlreadyInside;
            return false;
        }

        int w = Mathf.Max(1, item.Def.width);
        int h = Mathf.Max(1, item.Def.height);

        if (w > _width || h > _height)
        {
            reason = AddFailReason.TooLarge;
            return false;
        }

        if (!Inside(col, row, w, h))
        {
            reason = AddFailReason.NoSpace;
            return false;
        }

        uint baseMask = (w == 32) ? 0xFFFFFFFFu : ((1u << w) - 1u);
        uint shiftedMask = baseMask << col;

        if (!CanPlaceAtFast(row, h, shiftedMask))
        {
            reason = AddFailReason.NoSpace;
            return false;
        }

        PlaceAt(item, col, row, w, h, shiftedMask);
        return true;
    }

    // ===== Preview check =====
    public bool CanPlaceAt(int col, int row, int w, int h)
    {
        if (w < 1 || h < 1) return false;
        if (w > _width || h > _height) return false;
        if (!Inside(col, row, w, h)) return false;

        uint baseMask = (w == 32) ? 0xFFFFFFFFu : ((1u << w) - 1u);
        uint shiftedMask = baseMask << col;
        return CanPlaceAtFast(row, h, shiftedMask);
    }

    public string ToMatrix01String(bool withHeader)
    {
        var sb = new StringBuilder();

        if (withHeader)
            sb.AppendLine($"Backpack {_width}x{_height}");

        for (int r = 0; r < _height; r++)
        {
            for (int c = 0; c < _width; c++)
            {
                sb.Append(_grid[r, c] == 0 ? '0' : '1');
                if (c < _width - 1) sb.Append(' ');
            }
            if (r < _height - 1) sb.AppendLine();
        }

        return sb.ToString();
    }

    // ===== internals =====
    private bool Inside(int col, int row, int w, int h)
    {
        return col >= 0 && row >= 0 &&
               w >= 1 && h >= 1 &&
               col + w <= _width &&
               row + h <= _height;
    }

    private bool CanPlaceAtFast(int startRow, int h, uint shiftedMask)
    {
        int endRow = startRow + h;
        for (int r = startRow; r < endRow; r++)
        {
            if ((_rowMask[r] & shiftedMask) != 0)
                return false;
        }
        return true;
    }

    private bool IsCellOccupiedFast(int col, int row)
    {
        uint bit = 1u << col;
        return (_rowMask[row] & bit) != 0;
    }

    private void PlaceAt(ItemInstance item, int col, int row, int w, int h, uint shiftedMask)
    {
        int endRow = row + h;

        for (int r = row; r < endRow; r++)
            _rowMask[r] |= shiftedMask;

        for (int r = row; r < endRow; r++)
            for (int c = col; c < col + w; c++)
                _grid[r, c] = item.Id;

        _items[item.Id] = item;
        _placements[item.Id] = new Placement
        {
            col = col,
            row = row,
            w = w,
            h = h,
            rowBitMaskShifted = shiftedMask
        };
    }

    private void ClearPlacement(Placement p)
    {
        int endRow = p.row + p.h;

        for (int r = p.row; r < endRow; r++)
            _rowMask[r] &= ~p.rowBitMaskShifted;

        for (int r = p.row; r < endRow; r++)
            for (int c = p.col; c < p.col + p.w; c++)
                _grid[r, c] = 0;
    }
}
