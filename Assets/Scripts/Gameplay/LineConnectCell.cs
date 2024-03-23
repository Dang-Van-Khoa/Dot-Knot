using System;
using System.Collections.Generic;
using UnityEngine;

public class LineConnectCell : MonoBehaviour, BaseLine
{
    private readonly GameModel _gameModel = GameModel.Instance;
    private LineRenderer _lr;
    private static readonly int Color1 = Shader.PropertyToID("_Color");

    public void ShowLine(DotData dotData, float width)
    {
        _lr = GetComponent<LineRenderer>();
        Id = dotData.id;
        _lr.startColor = dotData.color;
        _lr.endColor = dotData.color;
        _gameModel.baseLines.Add(this);
        _lr.widthMultiplier = width;
    }

    public void SetPositionLine(DotData dotData, TypeAction typeAction, List<Cell> cells, Action<int> setCell)
    {
        var positionCount = _lr.positionCount;
        positionCount++;

        switch (typeAction)
        {
            case TypeAction.Down:
                _lr.positionCount = positionCount;
                _lr.SetPosition(positionCount - 1, dotData.cell.pos);
                setCell.Invoke(dotData.id);
                break;
            case TypeAction.Drag:
                
                break;
            case TypeAction.Exit:
                break;
            default:
                Debug.Log("not action");
                break;
        }
        
    }

    private bool IsCellHasLineAcross(List<Cell> cells)
    {
        return false;
    }

    public int Id { get; set; }
}