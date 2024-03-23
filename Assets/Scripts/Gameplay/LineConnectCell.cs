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

    private void OnMouseDown()
    {
        var idDisMin = FindIdDisMin(_cells);
        CutLineConnect(idDisMin);
    }
    
    private void OnMouseDrag()
    {
        //throw new NotImplementedException();
    }
    
    private void OnMouseExit()
    {
        //throw new NotImplementedException();
    }

    public void ShowLine(DotData dotData, List<Cell> cells, float width)
    {
        _cells = cells;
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
                CellAcross.Add(dotData.cell);
                _lr.positionCount = CellAcross.Count;
                _lr.SetPosition(_lr.positionCount - 1, dotData.cell.pos);
                foreach (var bd in  _gameModel.baseDots.Where(b => b.IdDot == dotData.id))
                {
                    bd.IsStart = bd.IdCell == dotData.cell.id;
                }
                break;
            case TypeAction.Drag:
                FindCellSetLine(dotData, cells);
                break;
            case TypeAction.Exit:
                break;
            default:
                Debug.Log("not action");
                break;
        }
        
        SetMeshLine();
    }
    
    public List<Cell> CellAcross { get; set; }

    private void FindCellSetLine(DotData dotData, List<Cell> cells)
    {
        var mouseWorldPos = Camera.main != null ? (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) : Vector2.zero;
        var idDisMin = FindIdDisMin(cells);
        var disMin = Vector3.Distance(cells[idDisMin].pos, mouseWorldPos);;
        
        if(disMin > dotData.cell.cellSize * Mathf.Sqrt(2) / 2) return;
        if (CellAcross.Find(c => c.id == idDisMin) != null)
        {
            CutLineConnect(idDisMin);
        }
        else
        {
            if(!CellAcross.Contains(cells.Find(c => c.id == idDisMin)))
                CellAcross.Add(cells.Find(c => c.id == idDisMin));
            _lr.positionCount = CellAcross.Count;
            _lr.SetPosition(_lr.positionCount - 1, cells.Find(c => c.id == idDisMin).pos);
        }
    }

    private void CutLineConnect(int idDisMin)
    {
        var index = CellAcross.IndexOf(CellAcross.Find(c => c.id == idDisMin));
        if(index == CellAcross.Count - 1) return;
        Debug.Log($"CutLineConnect: {index} : {CellAcross.Count}");
        CellAcross.RemoveRange(index + 1, CellAcross.Count - index - 1);
        _lr.positionCount = CellAcross.Count;
        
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
        float dismin = Vector3.Distance(cells.First().pos, mouseWorldPos);;
        var id = cells.First().id;
        foreach (var c in cells)
        {
            var dis = Vector3.Distance(c.pos, mouseWorldPos);
            if (!(dis < dismin)) continue;
            dismin = dis;
            id = c.id;
        }
        return id;
    }

    public int Id { get; set; }
}