using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LineConnectCell : MonoBehaviour, BaseLine
{
    private readonly GameModel _gameModel = GameModel.Instance;
    private LineRenderer _lr;
    private MeshCollider _meshCollider;
    private static readonly int Color1 = Shader.PropertyToID("_Color");
    private List<Cell> _cells;
    private DotData _dotData;

    private void OnMouseDown()
    {
        var idDisMin = FindIdDisMin(_cells);
        CutLineConnect(idDisMin, CellAcross);
        if(_cells[FindIdDisMin(_cells)].isDot) return;
        isConnect = false;
    }
    
    private void OnMouseDrag()
    {
        if(CheckCellIsConnectAfterConnectDot()) return;
        FindCellSetLine(_dotData, _cells);
    }
    
    private void OnMouseExit()
    {
        var idDisMin = FindIdDisMin(_cells);
        if (_cells[idDisMin].isDot && idDisMin != _dotData.cell.id && _dotData.id == _gameModel.baseDots.Find(bd => bd.IdCell == idDisMin).IdDot)
        {
            isConnect = true;
        }
        else
        {
            isConnect = false;
        }
        
        if(_gameModel.baseLines.Count(bl => bl.isConnect) >= _gameModel.baseDots.Count / 2)
        {
            Signals.Get<WinGameSignals>().Dispatch();
        }
    }

    public void ShowLine(DotData dotData, List<Cell> cells, float width)
    {
        _cells = cells;
        _dotData = dotData;
        _lr = GetComponent<LineRenderer>();
        _meshCollider = GetComponent<MeshCollider>();
        CellAcross = new List<Cell>();
        Id = dotData.id;
        _lr.positionCount = 0;
        _lr.startColor = dotData.color;
        _lr.endColor = dotData.color;
        _gameModel.baseLines.Add(this);
        _lr.widthMultiplier = width;
    }

    public void SetPositionLine(DotData dotData, TypeAction typeAction, List<Cell> cells)
    {
        switch (typeAction)
        {
            case TypeAction.Down:
                foreach (var bl in _gameModel.baseLines.Where(bl => bl.Id == dotData.id))
                {
                    bl.CellAcross.Clear();
                }
                CellAcross.Add(dotData.cell);
                _lr.positionCount = CellAcross.Count;
                _lr.SetPosition(_lr.positionCount - 1, dotData.cell.pos);
                foreach (var bd in  _gameModel.baseDots.Where(b => b.IdDot == dotData.id))
                {
                    bd.IsStart = bd.IdCell == dotData.cell.id;
                }
                break;
            case TypeAction.Drag:
                if(CheckCellIsConnectAfterConnectDot()) return;
                FindCellSetLine(dotData, cells);
                break;
            case TypeAction.Exit:
                var idDisMin = FindIdDisMin(cells);
                if (cells[idDisMin].isDot && idDisMin != dotData.cell.id && dotData.id == _gameModel.baseDots.Find(bd => bd.IdCell == idDisMin).IdDot)
                {
                    isConnect = true;
                }
                else
                {
                    isConnect = false;
                }
                if(_gameModel.baseLines.Count(bl => bl.isConnect) >= _gameModel.baseDots.Count / 2)
                {
                    Signals.Get<WinGameSignals>().Dispatch();
                }
                break;
            default:
                Debug.Log("not action");
                break;
        }
        
        SetMeshLine();
    }
    
    public List<Cell> CellAcross { get; set; }
    public bool isConnect { get; set; }

    private void FindCellSetLine(DotData dotData, List<Cell> cells)
    {
        var mouseWorldPos = Camera.main != null ? (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) : Vector2.zero;
        var idDisMin = FindIdDisMin(cells);
        var disMin = Vector3.Distance(CellAcross.Last().pos, mouseWorldPos);
        
        if(disMin > dotData.cell.cellSize * Mathf.Sqrt(2) / 2) return;
        Debug.Log(disMin);
        if (CellAcross.Find(c => c.id == idDisMin) != null)
        {
            CutLineConnect(idDisMin, CellAcross);
            if(_cells[idDisMin].isDot) return;
            isConnect = false;
        }
        else
        {
            if(cells.Find(c => c.id == idDisMin).isDot)
            {
                if (dotData.cell.id != idDisMin && Id == _gameModel.baseDots.Find(bd => bd.IdCell == idDisMin).IdDot)
                    AddLineConnect(cells, idDisMin);
            }
            else
            {
                AddLineConnect(cells, idDisMin);
            }
        }
    }

    private void CheckCellHasLineConnect(int idDisMin)
    {
        foreach (var b in _gameModel.baseLines.Where(b => !ReferenceEquals(b, this)))
        {
            if (b.CellAcross.Find(c => c.id == idDisMin) != null)
            {
                Debug.Log($"CheckCellHasLineConnect: {idDisMin}");
                b.CutLineConnect(idDisMin, b.CellAcross, true);
                b.isConnect = false;
            }
        }
    }

    private bool CheckCellIsConnectAfterConnectDot()
    {
        if (!CellAcross.Last().isDot) return false;
        var idDisMin = FindIdDisMin(_cells);
        if (_cells.Find(c => c.id == idDisMin).isDot) return false;
        if (idDisMin == CellAcross.Last().id) return false;
        if (CellAcross.Count < 2) return false;
        var idFindDisMin = CellAcross[^2].id;
        var lId = new List<int>();
        lId.Add(idFindDisMin);
        for (int i = 0; i < 2; i++)
        {
            idFindDisMin = FindIdMinLastSecondLine(lId, idDisMin);
            lId.Add(idFindDisMin);
        }

        if (lId.Last() != idDisMin) return false;
        CutLineConnect(CellAcross[^2].id, CellAcross);
        lId.Remove(lId.First());
        foreach (var l in lId)
        {
            AddLineConnect(_cells, l);
        }

        return true;
    }

    private void AddLineConnect(List<Cell> cells, int idDisMin)
    {
        if(!CellAcross.Contains(cells.Find(c => c.id == idDisMin)))
        {
            CheckCellHasLineConnect(idDisMin);
            CellAcross.Add(cells.Find(c => c.id == idDisMin));
        }
        _lr.positionCount = CellAcross.Count;
        _lr.SetPosition(_lr.positionCount - 1, cells.Find(c => c.id == idDisMin).pos);
    }

    public void CutLineConnect(int idDisMin, List<Cell> cellAcross, bool isLineCutLine = false)
    {
        var index = cellAcross.IndexOf(cellAcross.Find(c => c.id == idDisMin));
        if(index == cellAcross.Count - 1 && !isLineCutLine) return;
        cellAcross.RemoveRange(isLineCutLine? index : index + 1, isLineCutLine? cellAcross.Count - index : cellAcross.Count - index - 1);
        _lr.positionCount = cellAcross.Count;
        Debug.Log($"CheckCellHasLineConnect CutLineConnect: {idDisMin}");
        SetMeshLine();
    }

    private void SetMeshLine()
    {
        Mesh mesh = new Mesh();
        _lr.BakeMesh(mesh, true);
        _meshCollider.sharedMesh = mesh;
    }

    private int FindIdDisMin(List<Cell> cells)
    {
        var mouseWorldPos = Camera.main != null ? (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) : Vector2.zero;
        float disMin = Vector3.Distance(cells.First().pos, mouseWorldPos);;
        var id = cells.First().id;
        foreach (var c in cells)
        {
            var dis = Vector3.Distance(c.pos, mouseWorldPos);
            if (!(dis < disMin)) continue;
            disMin = dis;
            id = c.id;
        }
        return id;
    }

    private int FindIdMinLastSecondLine(List<int> idLastSecondLine, int idDisMin)
    {
        float disMin = Vector3.Distance(_cells.First().pos, _cells.Find(c => c.id == idLastSecondLine.Last()).pos);;
        var id = _cells.First().id;
        var cell = _cells.Where(c => !c.isDot);
        idLastSecondLine.ForEach(il =>
        {
            cell = cell.Where(c => c.id != il);
        });
        var cellDisMin = new List<Cell>();
        foreach (var c in cell)
        {
            var dis = Vector3.Distance(c.pos, _cells.Find(ce => ce.id == idLastSecondLine.Last()).pos);
            if ((dis <= disMin))
            {
                disMin = dis;
                cellDisMin.Add(c);
            }
        }
        
        foreach (var c in cellDisMin)
        {
            var dis = Vector3.Distance(c.pos, _cells.Find(ce => ce.id == idDisMin).pos);
            if (dis < Vector3.Distance(_cells.Find(ce => ce.id == idLastSecondLine.Last()).pos,
                    _cells.Find(ce => ce.id == idDisMin).pos))
            {
                id = c.id;
            }
        }
        return id;
    }

    public int Id { get; set; }
}