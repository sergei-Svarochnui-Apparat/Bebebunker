using UnityEngine;
using UnityEngine.UIElements;

public readonly struct GridLayout
{
    public readonly float cellPx;
    public readonly float originX;
    public readonly float originY;
    public readonly float gap;

    public GridLayout(float cellPx, float originX, float originY, float gap)
    {
        this.cellPx = cellPx;
        this.originX = originX;
        this.originY = originY;
        this.gap = gap;
    }
}

public sealed class GridLayoutCalculator
{
    private readonly float _cellSize;
    private readonly float _gap;
    private readonly float _padding;

    public GridLayoutCalculator(float cellSize, float gap, float padding)
    {
        _cellSize = cellSize;
        _gap = gap;
        _padding = padding;
    }

    public bool TryCompute(VisualElement grid, int cols, int rows, out GridLayout layout)
    {
        layout = default;
        if (grid == null) return false;

        float w = grid.contentRect.width;
        float h = grid.contentRect.height;
        if (w <= 1f || h <= 1f) return false;

        float maxCellW = (w - 2f * _padding - (cols - 1) * _gap) / cols;
        float maxCellH = (h - 2f * _padding - (rows - 1) * _gap) / rows;

        float cellPx = Mathf.Floor(Mathf.Max(1f, Mathf.Min(_cellSize, maxCellW, maxCellH)));

        layout = new GridLayout(cellPx, _padding, _padding, _gap);
        return true;
    }
}