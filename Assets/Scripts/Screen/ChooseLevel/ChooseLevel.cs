using System;
using System.Collections.Generic;
using EnhancedUI.EnhancedScroller;
using UnityEngine;
using UnityEngine.UI;

public class ChooseLevel : BaseScreen, IEnhancedScrollerDelegate
{
    [SerializeField] private EnhancedScroller scroll;
    [SerializeField] private EnhancedScrollerCellView cellPrefab;
    [SerializeField] private TextAsset textData;

    private readonly GameModel _gameModel = GameModel.Instance;
    private List<int> _stage;

    private void Awake()
    {
        scroll.Delegate = this;
    }

    public void ShowStage()
    {
        _gameModel.maxStage = Mathf.CeilToInt(textData.ToString().Split().Length / 30f);
        _gameModel.totalLevel = textData.ToString().Split().Length;

        _stage = new List<int>();
        for (var i = 0; i < _gameModel.StageShowView; i++)
        {
            _stage.Add(i);
        }
        if(_gameModel.StageShowView < _gameModel.maxStage)
            _stage.Add(KnotKey.NotShowMaxStage);
        
        scroll.ReloadData();
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return _stage.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return 900f;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        var cell = scroller.GetCellView(cellPrefab);
        cell.Cast<ItemStage>().ShowView(dataIndex);
        return cell;
    }
}