using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class BackpackRenderer
{
    private readonly List<Backpack.ItemView> _views = new(64);
    private readonly List<VisualElement> _itemRoots = new(64);
    private readonly List<Image> _itemImgs = new(64);

    public void DrawCells(VisualElement cellsLayer, int cols, int rows, GridLayout layout)
    {
        if (cellsLayer == null) return;
        cellsLayer.Clear();

        for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
        {
            var cell = new VisualElement { style = { position = Position.Absolute } };

            cell.style.left = layout.originX + c * (layout.cellPx + layout.gap);
            cell.style.top  = layout.originY + r * (layout.cellPx + layout.gap);
            cell.style.width  = layout.cellPx;
            cell.style.height = layout.cellPx;

            cell.style.backgroundColor = new Color(1, 1, 1, 0.05f);
            cell.pickingMode = PickingMode.Ignore;

            cellsLayer.Add(cell);
        }
    }

    public void DrawItems(VisualElement itemsLayer, Backpack bp, GridLayout layout)
    {
        if (itemsLayer == null || bp == null) return;

        bp.FillItemViews(_views);

        // ensure pool
        while (_itemRoots.Count < _views.Count)
        {
            var root = new VisualElement { style = { position = Position.Absolute } };

            root.style.backgroundColor = new Color(0f, 0.9f, 1f, 0.18f);
            root.style.borderTopLeftRadius = 6;
            root.style.borderTopRightRadius = 6;
            root.style.borderBottomLeftRadius = 6;
            root.style.borderBottomRightRadius = 6;

            var img = new Image
            {
                scaleMode = ScaleMode.ScaleToFit,
                tintColor = Color.white,
                pickingMode = PickingMode.Ignore
            };

            img.style.width = Length.Percent(100);
            img.style.height = Length.Percent(100);
            img.style.paddingLeft = 6;
            img.style.paddingRight = 6;
            img.style.paddingTop = 6;
            img.style.paddingBottom = 6;

            root.Add(img);

            _itemRoots.Add(root);
            _itemImgs.Add(img);
            itemsLayer.Add(root);
        }

        // update active
        for (int i = 0; i < _views.Count; i++)
        {
            var v = _views[i];

            var root = _itemRoots[i];
            var img  = _itemImgs[i];

            root.style.display = DisplayStyle.Flex;
            root.userData = v.id;

            SetRect(root, v.col, v.row, v.w, v.h, layout);
            img.sprite = v.def != null ? v.def.icon : null;
        }

        // hide extras
        for (int i = _views.Count; i < _itemRoots.Count; i++)
            _itemRoots[i].style.display = DisplayStyle.None;
    }

    public static void SetRect(VisualElement ve, int col, int row, int w, int h, GridLayout layout)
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
