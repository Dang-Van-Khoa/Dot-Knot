using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using UnityEngine;
using UnityEngine.UI;

public class ChooseLevel : BaseScreen, IEnhancedScrollerDelegate
{
    [SerializeField] private EnhancedScroller scroll;
    [SerializeField] private EnhancedScrollerCellView cellPrefab;
    [SerializeField] private TextAsset textData;
    [SerializeField] private Text txtTitle;
    [SerializeField] private Button btnBack;

    private readonly GameModel _gameModel = GameModel.Instance;
    private List<int> _stage;
    private List<float> _positionCell;
    [SerializeField] private float cellViewSize = 900;
    private Sequence _animScroll;

    private bool _isScrolling;
    private bool IsScrolling
    {
        get => _isScrolling;
        set
        {
            _isScrolling = value;
            AnimScroll(_isScrolling);
        }
    }

    private void Awake()
    {
        scroll.Delegate = this;
    }

    private void Start()
    {
        btnBack.onClick.AddListener(BackHome);
        
    }

    private void BackHome()
    {
        ScreenManager.LoadScene(ScreenManager.Home, view =>
        {
            var s = view.Cast<Home>();
            s.ShowAnim();
        });
    }
    public void ShowStage()
    {
        _gameModel.maxStage = Mathf.CeilToInt((float)textData.ToString().Split().Length / KnotKey.StageShow);
        _gameModel.totalLevel = textData.ToString().Split().Length;

        _stage = new List<int>();
        for (var i = 0; i < _gameModel.StageShowView; i++)
        {
            _stage.Add(i);
        }
        if(_gameModel.StageShowView < _gameModel.maxStage)
            _stage.Add(KnotKey.NotShowMaxStage);
        InitPositionsCell();
        scroll.ReloadData(Mathf.Min(1, _gameModel.CurrentStage/(_stage.Count - (scroll.ScrollRectSize / cellViewSize))));
        SetTitleStage(_gameModel.CurrentStage);
    }
    
    private void InitPositionsCell()
    {
        _positionCell = new List<float>();
        for (var i = 0; i < _stage.Count; i++)
        {
            _positionCell.Add(i * (cellViewSize + scroll.spacing));
        }
    }

    private void Update()
    {
        if (scroll.LinearVelocity != 0 && !scroll.IsScrolling)
        {
            IsScrolling = !scroll.IsScrolling;
        }
        else if (scroll.LinearVelocity == 0 && scroll.IsScrolling)
        {
            IsScrolling = !scroll.IsScrolling;
        }
    }

    private void AnimScroll(bool isScroll)
    {
        if (isScroll) return;
        var indexElementMin = _positionCell.IndexOfMinCompareTo(scroll.ScrollPosition);
        _animScroll?.Kill();
        _animScroll = DOTween.Sequence().Append(DOVirtual.Float(scroll.ScrollPosition, _positionCell[indexElementMin],
            1f, (s) =>
            {
                scroll.ScrollPosition = s;
            })).AppendCallback(() => SetTitleStage(indexElementMin));
    }

    private void SetTitleStage(int stage)
    {
        txtTitle.text = $"Stage {stage + 1}";
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return _stage.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return cellViewSize;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        var cell = scroller.GetCellView(cellPrefab);
        cell.Cast<ItemStage>().ShowView(_stage[dataIndex]);
        SetTitleStage(_stage[dataIndex]);
        Debug.Log($"ShowStage: {scroll.IsScrolling}");
        return cell;
    }
}