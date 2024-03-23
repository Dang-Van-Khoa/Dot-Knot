using System;
using System.Collections.Generic;

public interface BaseLine
{
    int Id { get; set; }
    void SetPositionLine(DotData dotData, TypeAction typeAction, List<Cell> cells, Action<int> setCell);
}
