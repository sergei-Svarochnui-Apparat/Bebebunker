using System.Collections.Generic;
using UnityEngine;

public sealed class Backpack
{
    private readonly int _width;
    private readonly int _height;

    private readonly uint[] _rowMask; // occupancy per row (width <= 32)

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    private readonly int[,] _debugGrid; // optional debug
#endif

    private readonly Dictionary<int, ItemInstance> _items = new();
    private readonly Dictionary<int, Placement> _placements = new();

    private struct Placement
    {
        public int col, row, w, h;
        public uint rowMaskShifted;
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

        _rowMask = new uint[_height];

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        _debugGrid = new int[_height, _width];
#endif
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

    public bool TryAdd(ItemInstance item, out Vector2Int placeAt, out AddFailReason reason)
    {
        placeAt = default;
        reason = AddFailReason.None;

        if (item == null || item.Def == null) { reason = AddFailReason.NullItem; return false; }
        if (_items.ContainsKey(item.Id)) { reason = AddFailReason.AlreadyInside; return false; }

        int w = Mathf.Max(1, item.Def.width);
        int h = Mathf.Max(1, item.Def.height);

        if (w > _width || h > _height) { reason = AddFailReason.TooLarge; return false; }

        uint baseMask = (w == 32) ? 0xFFFFFFFFu : ((1u << w) - 1u);

        int maxRow = _height - h;
        int maxCol = _width - w;

        for (int row = 0; row <= maxRow; row++)
        {
            for (int col = 0; col <= maxCol; col++)
            {
                uint shifted = baseMask << col;
                if (!CanPlaceAtFast(row, h, shifted)) continue;

                PlaceAt(item, col, row, w, h, shifted);
                placeAt = new Vector2Int(col, row);
                return true;
            }
        }

        reason = AddFailReason.NoSpace;
        return false;
    }

    public bool RemoveById(int itemId)
    {
        if (!_placements.TryGetValue(itemId, out var p)) return false;

        ClearPlacement(p);
        _placements.Remove(itemId);
        _items.Remove(itemId);
        return true;
    }

    public bool TryExtract(int itemId, out ItemInstance item, out ItemView view)
    {
        item = null;
        view = default;

        if (!_placements.TryGetValue(itemId, out var p)) return false;
        if (!_items.TryGetValue(itemId, out item) || item.Def == null) return false;

        view = new ItemView(itemId, item.Def, p.col, p.row, p.w, p.h);

        ClearPlacement(p);
        _placements.Remove(itemId);
        _items.Remove(itemId);
        return true;
    }

    public bool TryPlaceAt(ItemInstance item, int col, int row, out AddFailReason reason)
    {
        reason = AddFailReason.None;

        if (item == null || item.Def == null) { reason = AddFailReason.NullItem; return false; }
        if (_items.ContainsKey(item.Id)) { reason = AddFailReason.AlreadyInside; return false; }

        int w = Mathf.Max(1, item.Def.width);
        int h = Mathf.Max(1, item.Def.height);

        if (w > _width || h > _height) { reason = AddFailReason.TooLarge; return false; }
        if (!Inside(col, row, w, h)) { reason = AddFailReason.NoSpace; return false; }

        uint baseMask = (w == 32) ? 0xFFFFFFFFu : ((1u << w) - 1u);
        uint shifted = baseMask << col;

        if (!CanPlaceAtFast(row, h, shifted)) { reason = AddFailReason.NoSpace; return false; }

        PlaceAt(item, col, row, w, h, shifted);
        return true;
    }

    public bool CanPlaceAt(int col, int row, int w, int h)
    {
        if (w < 1 || h < 1) return false;
        if (w > _width || h > _height) return false;
        if (!Inside(col, row, w, h)) return false;

        uint baseMask = (w == 32) ? 0xFFFFFFFFu : ((1u << w) - 1u);
        uint shifted = baseMask << col;

        return CanPlaceAtFast(row, h, shifted);
    }

    private bool Inside(int col, int row, int w, int h)
        => col >= 0 && row >= 0 && (col + w) <= _width && (row + h) <= _height;

    private bool CanPlaceAtFast(int startRow, int h, uint shiftedMask)
    {
        int end = startRow + h;
        for (int r = startRow; r < end; r++)
            if ((_rowMask[r] & shiftedMask) != 0) return false;
        return true;
    }

    private void PlaceAt(ItemInstance item, int col, int row, int w, int h, uint shiftedMask)
    {
        int endRow = row + h;

        for (int r = row; r < endRow; r++)
            _rowMask[r] |= shiftedMask;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        for (int r = row; r < endRow; r++)
            for (int c = col; c < col + w; c++)
                _debugGrid[r, c] = item.Id;
#endif

        _items[item.Id] = item;
        _placements[item.Id] = new Placement { col = col, row = row, w = w, h = h, rowMaskShifted = shiftedMask };
    }

    private void ClearPlacement(Placement p)
    {
        int endRow = p.row + p.h;

        for (int r = p.row; r < endRow; r++)
            _rowMask[r] &= ~p.rowMaskShifted;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        for (int r = p.row; r < endRow; r++)
            for (int c = p.col; c < p.col + p.w; c++)
                _debugGrid[r, c] = 0;
#endif
    }
}
