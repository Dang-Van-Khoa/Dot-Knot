using System;
using System.Collections.Generic;

public interface BaseLine
{
    int Id { get; set; }
    void SetPositionLine(DotData dotData, TypeAction typeAction, List<Cell> cells);
    List<Cell> CellAcross { get; set; }
}
