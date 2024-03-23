using System;
using UnityEngine;

public class Grid
{
    private int width;
    private int height;
    private float cellSize;
    private Vector3 originPosition;
    private int[,] gridArray;

    public Grid(int width, int height, float cellSize, Vector3 originPosition)
    {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        this.originPosition = originPosition;

        gridArray = new int[width, height];
    }

    public void DrawGrid(Action<Vector3[]> draw)
    {
        for (int x = 0; x < gridArray.GetLength(0); x++)
        {
            for (int y = 0; y < gridArray.GetLength(1); y++)
            {
                draw.Invoke(new[]{GetPosition(x, y), GetPosition(x, y + 1)});
                draw.Invoke(new[]{GetPosition(x, y), GetPosition(x + 1, y)});
            }
        }
        draw.Invoke(new[]{GetPosition(0, height), GetPosition(width, height)});
        draw.Invoke(new[]{GetPosition(width, 0), GetPosition(width, height)});
    }
    private Vector3 GetPosition(int x, int y)
    {
        return new Vector3(x, y) * cellSize + originPosition;
    }
}