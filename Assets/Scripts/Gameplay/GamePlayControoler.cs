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
    [SerializeField] private new Camera camera;
    [SerializeField] private TextMeshPro txt, txtTime;
    
    private readonly GameModel _gameModel = GameModel.Instance;
    private readonly WinGameSignals _winGameSignals = Signals.Get<WinGameSignals>();

    private List<Cell> _cells;
    private LevelData _levelData;
    private long _time;
    private Coroutine _crTimeCount;

    private void ShowLevel(int levelShow)
    {
        InitData(levelShow);
        AddCell(_levelData);
        ShowDot(_levelData);
    }

    private void OnEnable()
    {
        _winGameSignals.AddListener(OnWinGame);
    }

    private void OnDisable()
    {
        _winGameSignals.RemoveListener(OnWinGame);
    }

    private void InitData(int levelShow)
    {
        _time = 0;
        if(_crTimeCount != null) StopCoroutine(_crTimeCount);
        _crTimeCount = StartCoroutine(_time.StartCountTimer(UpdateTime));
        
        _gameModel.baseLines = new List<BaseLine>();
        _gameModel.baseDots = new List<BaseDot>();
        _gameModel.LevelShow = levelShow;
        _levelData = new LevelData(textData, levelShow);
        var grid = new Grid(_levelData.edges, _levelData.edges, _levelData.cellsize, Vector2.one * -(_levelData.edges * _levelData.cellsize / 2f));
        grid.DrawGrid(DrawLineGrid);
    }

    private void UpdateTime(long time)
    {
        _gameModel.timeUseInLevel = time;
        txtTime.text = StringUtils.FormatTimeLeft(time);
    }

    private void OnWinGame()
    {
        PopupManager.OpenPopup(PopupId.CompletionPopup, view =>
        {
            var p = view.Cast<LevelComplete>();
            p.Confirm(NextLevel);
            p.Close(NextLevel);
        });
    }

    private void NextLevel()
    {
        _gameModel.LevelShow++;
        transform.DestroyChildrenActive();
        ShowLevel(_gameModel.LevelShow);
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
            objDotStart.SetDot(dotOne, DrawLine);
            objDotEnd.SetDot(dotTwo, DrawLine);
            this.WaitTimeout(() =>
            {
                objDotStart.ShowDot();
                objDotEnd.ShowDot();
            }, d.id / 10f);
        }
    }

    private void DrawLine(DotData dotData, TypeAction typeAction)
    {
        var line = _gameModel.baseLines.Find(b => b.Id == dotData.id);
        if (line != null)
        {
            line.SetPositionLine(dotData, typeAction, _cells);
        }
        else
        {
            var lineOnj = Instantiate(lineConnect, transform);
            lineOnj.ShowLine(dotData, _cells, _levelData.cellsize / 4);
            lineOnj.SetPositionLine(dotData, typeAction, _cells);
        }
    }

    private void AddCell(LevelData l)
    {
        var cellData = new CellsData(l);
        _cells = cellData.cells;
        foreach (var c in _cells)
        {
            // var t = Instantiate(txt,  c.pos, Quaternion.identity, transform);
            // t.Show();
            // t.SetText(c.isDot.ToString());
        }
    }

    private void DrawLineGrid(Vector3[] pos)
    {
        var line = Instantiate(lr, transform);
        line.positionCount = 2;
        line.SetPositions(pos);
        line.Show();
    }

    // private void Update()
    // {
    //     if(Input.GetMouseButtonDown(0))
    //     {
    //         var mouseWorldPos = (Vector2)camera.ScreenToWorldPoint(Input.mousePosition);
    //         float dismin = 100;
    //         var id = -1;
    //         foreach (var c in _cells)
    //         {
    //             var dis = Vector3.Distance(c.pos, mouseWorldPos);
    //             if (!(dis < dismin)) continue;
    //             dismin = dis;
    //             id = c.id;
    //         }
    //         if(dismin > _levelData.cellsize * Mathf.Sqrt(2) / 2) return;
    //         Debug.Log($"min id: {id}");
    //     }
    // }
}