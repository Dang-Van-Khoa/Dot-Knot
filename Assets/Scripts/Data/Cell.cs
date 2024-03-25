using UnityEngine;

public class Cell
{
    public int id;
    public Vector2 pos;
    public float cellSize;
    public bool isDot;
    

    public Cell(int id, Vector2 pos, float cellSize, bool isDot)
    {
        this.id = id;
        this.pos = pos;
        this.cellSize = cellSize;
        this.isDot = isDot;
    }
}