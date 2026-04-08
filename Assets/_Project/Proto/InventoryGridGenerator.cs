using System.Collections.Generic;
using UnityEngine;

public class InventoryGridGenerator : MonoBehaviour
{
    [Header("Grid Size")]
    [SerializeField] private int columns = 5;
    [SerializeField] private int rows = 4;

    [Header("References")]
    [SerializeField] private RectTransform gridParent;
    [SerializeField] private GameObject cellPrefab;

    [Header("Cell Layout")]
    [SerializeField] private Vector2 cellSize = new Vector2(80, 80);
    [SerializeField] private Vector2 spacing = new Vector2(10, 10);
    [SerializeField] private Vector2 startOffset = Vector2.zero;

    private readonly List<GameObject> _spawnedCells = new();

    private void Start()
    {
        GenerateGrid();
    }

    [ContextMenu("Generate Grid")]
    public void GenerateGrid()
    {
        if (gridParent == null)
        {
            Debug.LogWarning("Grid Parent не назначен.");
            return;
        }

        if (cellPrefab == null)
        {
            Debug.LogWarning("Cell Prefab не назначен.");
            return;
        }

        ClearGrid();

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                GameObject cell = Instantiate(cellPrefab, gridParent);
                cell.name = $"Cell_{x}_{y}";

                RectTransform rect = cell.GetComponent<RectTransform>();
                if (rect != null)
                {
                    rect.anchorMin = new Vector2(0, 1);
                    rect.anchorMax = new Vector2(0, 1);
                    rect.pivot = new Vector2(0, 1);

                    rect.sizeDelta = cellSize;

                    float posX = startOffset.x + x * (cellSize.x + spacing.x);
                    float posY = startOffset.y - y * (cellSize.y + spacing.y);

                    rect.anchoredPosition = new Vector2(posX, posY);
                }

                _spawnedCells.Add(cell);
            }
        }

        ResizeParent();
    }

    [ContextMenu("Clear Grid")]
    public void ClearGrid()
    {
        for (int i = _spawnedCells.Count - 1; i >= 0; i--)
        {
            if (_spawnedCells[i] != null)
            {
                DestroyImmediate(_spawnedCells[i]);
            }
        }

        _spawnedCells.Clear();

        for (int i = gridParent.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(gridParent.GetChild(i).gameObject);
        }
    }

    private void ResizeParent()
    {
        float width = columns * cellSize.x + (columns - 1) * spacing.x;
        float height = rows * cellSize.y + (rows - 1) * spacing.y;

        gridParent.sizeDelta = new Vector2(width, height);
    }
}