using System;
using System.Collections.Generic;

public interface BaseLine
{
    int Id { get; set; }
    void SetPositionLine(DotData dotData, TypeAction typeAction, List<Cell> cells);
    void CutLineConnect(int idDisMin, List<Cell> cellAcross, bool isLineCutLine);
    List<Cell> CellAcross { get; set; }
    bool isConnect { get; set; }
}
