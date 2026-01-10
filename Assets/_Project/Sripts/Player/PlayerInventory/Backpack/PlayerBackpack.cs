using System;
using System.Text;
using UnityEngine;

public class PlayerBackpack
{
    public int Width  { get; private set; }
    public int Height { get; private set; }
    
    public int MaxWidth  { get; }
    public int MaxHeight { get; }
    
    public ulong[] Rows { get; }

    public PlayerBackpack(int maxWidth, int maxHeight)
    {
        if (maxWidth <= 0) throw new ArgumentOutOfRangeException(nameof(maxWidth));
        if (maxHeight <= 0) throw new ArgumentOutOfRangeException(nameof(maxHeight));
        if (maxWidth > 64) throw new ArgumentOutOfRangeException(nameof(maxWidth), "Для ulong maxWidth должен быть <= 64.");
        
        MaxWidth = maxWidth;
        MaxHeight = maxHeight;
        
        Rows = new ulong[maxHeight];
        
    }
    
    public void Resize(int width, int height)
    {
        if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
        if (width > MaxWidth) throw new ArgumentOutOfRangeException(nameof(width), "width больше MaxWidth.");
        if (height > MaxHeight) throw new ArgumentOutOfRangeException(nameof(height), "height больше MaxHeight.");

        Width = width;
        Height = height;
        
        if (Width < 64)
        {
            ulong keepMask = (1UL << Width) - 1UL;
            
            for (int y = 0; y < Height; y++)
                Rows[y] &= keepMask;
        }
        
    }
    
    public bool CanPlace(int x, int y, int w, int h) => CanPlaceRectAt(x, y, w, h);

    public void ClearRectAt(int x, int y, int w, int h)
    {
        ulong mask = MakeMask(x, w);
        for (int iy = 0; iy < h; iy++)
            Rows[y + iy] &= ~mask; 
    }

    public void PlaceRectAt(int x, int y, int itemW, int itemH)
    {
        if (!CanPlaceRectAt(x, y, itemW, itemH))
        {
            Debug.Log($"Can't place {itemW}x{itemH} at ({x},{y}) in {Width}x{Height}");
            return;
        }
        
        ulong mask = MakeMask(x, itemW);
        
        for (int iy = 0; iy < itemH; iy++)
            Rows[y + iy] |= mask;
    }

    public bool TryFindPlace(int itemW, int itemH, out int foundX, out int foundY)
    {
        foundX = -1;
        foundY = -1;

        if (itemW <= 0 || itemH <= 0) return false;
        if (itemW > Width || itemH > Height) return false;
        
        for (int y = 0; y <= Height - itemH; y++)
        {
            for (int x = 0; x <= Width - itemW; x++)
            {
                if (CanPlaceRectAt(x, y, itemW, itemH))
                {
                    foundX = x;
                    foundY = y;
                    return true;
                }
            }
        }
        
        return false;
    }
    
    public void ClearAllRows()
    {
        for (int i = 0; i < Rows.Length; i++)
            Rows[i] = 0UL;
    }

    private bool CanPlaceRectAt(int x, int y, int itemW, int itemH)
    {
        if (itemW <= 0 || itemH <= 0) return false;
        if (x < 0 || y < 0) return false;
        if (x + itemW > Width) return false;
        if (y + itemH > Height) return false;
        
        ulong mask = MakeMask(x, itemW);
        
        for (int iy = 0; iy < itemH; iy++)
        {
            if ((Rows[y + iy] & mask) != 0)
                return false;
        }
        
        return true;
    }
    
    private ulong MakeMask(int x, int itemW)
    {
        // itemW <= 64, x >= 0
        ulong baseMask = (itemW == 64) ? ulong.MaxValue : ((1UL << itemW) - 1UL);
        return baseMask << x;
    }
    
    
    
    // для дебага и тестов
    public void ToggleCell(int x, int y)
    {
        if ((uint)x >= (uint)Width)  throw new ArgumentOutOfRangeException(nameof(x));
        if ((uint)y >= (uint)Height) throw new ArgumentOutOfRangeException(nameof(y));

        Rows[y] ^= (1UL << x);
    }
    
    public string Draw()
    {
        var sb = new StringBuilder(Height * (Width + 1));

        for (int y = 0; y < Height; y++)
        {
            ulong row = Rows[y];

            for (int x = 0; x < Width; x++)
            {
                bool occupied = ((row >> x) & 1UL) != 0;
                sb.Append(occupied ? '1' : '0');
            }

            if (y < Height - 1)
                sb.Append('\n');
        }

        return sb.ToString();
    }
}
