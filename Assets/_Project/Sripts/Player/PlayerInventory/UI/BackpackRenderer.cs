using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class BackpackRenderer
{
    private readonly List<Backpack.ItemView> _items = new(64);

    public void DrawCells(VisualElement cellsLayer, int cols, int rows, GridLayout layout)
    {
        if (cellsLayer == null) return;
        cellsLayer.Clear();

        for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
        {
            var cell = new VisualElement { style = { position = Position.Absolute } };

            cell.style.left = layout.originX + c * (layout.cellPx + layout.gap);
            cell.style.top = layout.originY + r * (layout.cellPx + layout.gap);
            cell.style.width = layout.cellPx;
            cell.style.height = layout.cellPx;

            cell.style.backgroundColor = new Color(1, 1, 1, 0.05f);
            cellsLayer.Add(cell);
        }
    }

    public void DrawItems(VisualElement itemsLayer, Backpack bp, GridLayout layout)
    {
        if (itemsLayer == null || bp == null) return;

        itemsLayer.Clear();
        bp.FillItemViews(_items);

        for (int i = 0; i < _items.Count; i++)
        {
            var it = _items[i];

            var root = new VisualElement { style = { position = Position.Absolute } };
            root.userData = it.id; // IMPORTANT for drag: store itemId here

            SetRect(root, it.col, it.row, it.w, it.h, layout);

            root.style.backgroundColor = new Color(0f, 0.9f, 1f, 0.18f);
            root.style.borderTopLeftRadius = 6;
            root.style.borderTopRightRadius = 6;
            root.style.borderBottomLeftRadius = 6;
            root.style.borderBottomRightRadius = 6;

            var img = new Image
            {
                scaleMode = ScaleMode.ScaleToFit,
                tintColor = Color.white,
                sprite = it.def != null ? it.def.icon : null
            };

            img.style.width = Length.Percent(100);
            img.style.height = Length.Percent(100);
            img.style.paddingLeft = 6;
            img.style.paddingRight = 6;
            img.style.paddingTop = 6;
            img.style.paddingBottom = 6;

            root.Add(img);
            itemsLayer.Add(root);
        }
    }

    private static void SetRect(VisualElement ve, int col, int row, int w, int h, GridLayout layout)
    {
        float x = layout.originX + col * (layout.cellPx + layout.gap);
        float y = layout.originY + row * (layout.cellPx + layout.gap);

        float ww = w * layout.cellPx + (w - 1) * layout.gap;
        float hh = h * layout.cellPx + (h - 1) * layout.gap;

        ve.style.left = x;
        ve.style.top = y;
        ve.style.width = ww;
        ve.style.height = hh;
    }
}
