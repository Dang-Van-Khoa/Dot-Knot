using UnityEngine;

public class Cell
{
    public int id;
    public Vector2 pos;
    public bool isSetLine;

    public Cell(int id, Vector2 pos)
    {
        this.id = id;
        this.pos = pos;
    }
}