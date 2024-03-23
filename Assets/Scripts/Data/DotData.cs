using UnityEngine;

public class DotData
{
    public int id;
    public bool isStart;
    public Color color;
    public Cell cell;

    public DotData(int id, Cell cell, Color color, bool isStart = false)
    {
        this.id = id;
        this.color = color;
        this.cell = cell;
        this.isStart = isStart;
    }
}