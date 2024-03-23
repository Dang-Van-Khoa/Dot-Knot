using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class GamePlayControoler : MonoBehaviour
{
    [SerializeField] private Dot dot;
    [SerializeField] private LineConnectCell lineConnect;
    [SerializeField] private TextAsset textData;
    [SerializeField] private TextAsset textDataTutorial;
    [SerializeField] private LineRenderer lr;
    [SerializeField] private Camera camera;
    [SerializeField] private TextMeshPro txt;
    
    private readonly GameModel _gameModel = GameModel.Instance;

    private List<Cell> _cells;
    private LevelData _levelData;
    private void Start()
    {
        _gameModel.baseLines = new List<BaseLine>();
        _levelData = new LevelData(textData);
        var grid = new Grid(_levelData.edges, _levelData.edges, _levelData.cellsize, Vector2.one * -(_levelData.edges * _levelData.cellsize / 2f));
        grid.DrawGrid(DrawLineGrid);

        AddCell(_levelData);
        ShowDot(_levelData);
    }

    private void ShowDot(LevelData levelData)
    {
        foreach (var d in levelData.pointAcross)
        {
            var objDotStart = Instantiate(dot, transform);
            var objDotEnd = Instantiate(dot, transform);
            var cellDotStart = _cells.Find(c => c.id == d.points.First());
            var cellDotEnd = _cells.Find(c => c.id == d.points.Last());

            var dotOne = new DotData(d.id, cellDotStart, d.color);
            var dotTwo = new DotData(d.id, cellDotEnd, d.color);
            objDotStart.ShowDot(dotOne, DrawLine);
            objDotEnd.ShowDot(dotTwo, DrawLine);
            this.WaitTimeout(() =>
            {
                objDotStart.Show();
                objDotEnd.Show();
            }, d.id / 10f);
        }
    }

    private void DrawLine(DotData dotData, TypeAction typeAction)
    {
        var line = _gameModel.baseLines.Find(b => b.Id == dotData.id);
        if (line != null)
        {
            line.SetPositionLine(dotData, typeAction, _cells, (id) =>
            {
                _cells.Find(c => c.id == id).isSetLine = true;
            });
        }
        else
        {
            var lineOnj = Instantiate(lineConnect, transform);
            lineOnj.ShowLine(dotData, _levelData.cellsize / 2);
            lineOnj.SetPositionLine(dotData, typeAction, _cells, (id) =>
            {
                _cells.Find(c => c.id == id).isSetLine = true;
            });
        }
    }

    private void AddCell(LevelData l)
    {
        var cellData = new CellsData(l);
        _cells = cellData.cells;
        // foreach (var c in _cells)
        // {
        //     var t = Instantiate(txt,  c.pos, Quaternion.identity, transform);
        //     t.Show();
        //     t.SetText(c.id.ToString());
        // }
    }

    private void DrawLineGrid(Vector3[] pos)
    {
        var line = Instantiate(lr, transform);
        line.positionCount = 2;
        line.SetPositions(pos);
        line.Show();
    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            var mouseWorldPos = (Vector2)camera.ScreenToWorldPoint(Input.mousePosition);
            Debug.Log(mouseWorldPos);
            var min = _cells.Min(c => Vector3.Distance(c.pos, mouseWorldPos));
            float dismin = 100;
            var id = -1;
            foreach (var c in _cells)
            {
                var dis = Vector3.Distance(c.pos, mouseWorldPos);
                if (!(dis < dismin)) continue;
                dismin = dis;
                id = c.id;
                Debug.Log(c.id);
            }
            if(dismin > _levelData.cellsize * Mathf.Sqrt(2) / 2) return;
            Debug.Log($"min id: {id}");
        }
    }
}