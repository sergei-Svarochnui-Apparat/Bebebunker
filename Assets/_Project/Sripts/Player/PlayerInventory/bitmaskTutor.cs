using System;
using System.Text;
using UnityEngine;

public class bitmaskTutor : MonoBehaviour
{
    private uint mask;
    private const int W = 5;
    private const int H = 3;

    private const uint MASK = (1u << W) - 1u;
    private uint[] rowMask = new uint[H];

    private void Start()
    {
        rowMask[0] = 0;
        rowMask[0] |= (1u << 0); // col0
        rowMask[0] |= (1u << 3); // col3
        rowMask[0] &= MASK;
        
        rowMask[1] = 0;
        rowMask[1] |= (1u << 1); // col1
        rowMask[1] |= (1u << 2); // col2
        rowMask[1] |= (1u << 4); // col4
        rowMask[1] &= MASK;
        
        rowMask[2] = 0;
        rowMask[2] = ~rowMask[2]; // станет 32 единицы
        rowMask[2] &= MASK;       // обрежем до 5 единиц
        
        PrintRowMask("=== rowMask dump ===");
        //print(TryAddFirstFit(2, 1));
        TryPlaceAt(1, 0,2, 1);
    }
    
    
    
    
    private void SetBit(int i)
    {
        mask |= (1u << i);
    }
    
    private bool IsBitSet(int i)
    {
        return (mask & (1u << i)) != 0;
    }
    
    private void ClearBit(int i)
    {
        mask &= ~(1u << i);
    }

    private String Bits(uint value)
    {
        var sb = new StringBuilder();

        for (int i = 15; i >= 0; i--)
        {
            sb.Append(((value >> i) & 1u) == 1u ? "1" : "0");
            if (i % 4 == 0 && i != 0) sb.Append(" ");
        }
        
        return sb.ToString();
    }

    private void PrintRowMask(string title)
    {
        var sb = new StringBuilder();
        sb.AppendLine(title);

        for (int i = 0; i < H; i++)
        {
            sb.AppendLine($"row\t {i}:\t {Bits(rowMask[i])} (dec: {rowMask[i] & MASK})");
        }
        print(sb.ToString());
    }

    private bool Inside(int col, int row, int w, int h)
    {
        return col >= 0 && row >= 0 && w >= 1 && h >= 1 && col + w <= W && row + h <= H;
    }

    private bool TryPlaceAt(int col, int row, int w, int h)
    {
        if (!Inside(col, row, w, h))
        {
            print($"TryPlaceAt( {col}, {row}, {w}, {h}) -> out of bounds");
            return false;
        }

        uint itemMask = MakeMask(col, w);
        print($"itemMask: (col ={col}, w={w} = {Bits(itemMask)}");

        for (int r = row; r < row + h; r++)
        {
            if ((rowMask[r] & itemMask) != 0)
            {
                print($"TryPlaceAt( {col}, {row}, {w}, {h}) -> NO SPACE (collision on row {r})");
                PrintRowMask("===Current====");
                return false;
            }
        }

        for (int r = row; r < row + h; r++)
        {
            rowMask[r] = (rowMask[r] | itemMask) & MASK;
        }
        
        print($"TryPlaceAt({col},{row},{w},{h}) -> PLACED");
        PrintRowMask("=== AFTER PLACE ===");
        return true;
    }

    private bool TryAddFirstFit(int w, int h)
    {
        for (int row = 0; row <= H - h; row++)
        {
            for (int col = 0; col <= W - w; col++)
            {
                uint itemMask = MakeMask(col, w);

                bool canPlace = true;

                for (int r = row; r < row + h; r++)
                {
                    if ((rowMask[r] & itemMask) != 0)
                    {
                        canPlace = false;
                        break;
                    }
                    
                }
                
                if (!canPlace) continue;

                for (int r = row; r < row + h; r++)
                {
                    rowMask[r] = (rowMask[r] | itemMask) & MASK;
                }
                
                print($"TryAddFirstFit(w={w}, h={h}) -> PLACED at ({col},{row})");
                PrintRowMask("=== AFTER FIRST-FIT PLACE ===");
                return true;
            }
        }
        
        print($"TryAddFirstFit(w={w}, h={h}) -> NO SPACE");
        return false;
    }

    private uint MakeMask(int col, int w)
    {
        uint baseMask = (1u << w) - 1u;
        uint shifted = baseMask << col;
        return shifted & MASK;
    }
}
