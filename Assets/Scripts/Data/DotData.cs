using UnityEngine;

public class DotData
{
    public int id;
    public Color color;
    public Cell cell;

    public DotData(int id, Cell cell, Color color)
    {
        this.id = id;
        this.color = color;
        this.cell = cell;
    }
}