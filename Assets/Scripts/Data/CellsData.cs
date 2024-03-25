using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CellsData
{
    public List<Cell> cells;

    public CellsData(LevelData l)
    {
        var id = 0;
        cells = new List<Cell>();
        for (int i = l.edges - 1; i >= 0; i--)
        {
            for (int j = 0; j < l.edges; j++)
            {
                var posCell = new Vector2(j * l.cellsize - (l.edges * l.cellsize / 2f) + l.cellsize / 2f,
                    i * l.cellsize - (l.edges * l.cellsize / 2f)+ l.cellsize / 2f);
                var cell = new Cell(id, posCell, l.cellsize, CellIsDot(id, l.pointAcross));
                cells.Add(cell);
                id++;
            }
        }
    }

    private bool CellIsDot(int idCell, List<PointAcross> pointAcross)
    {
        foreach (var p in pointAcross)
        {
            if (p.points.First() == idCell) return true;
            if (p.points.Last() == idCell) return true;
        }

        return false;
    }
}