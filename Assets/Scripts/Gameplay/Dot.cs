using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public class Dot : MonoBehaviour, BaseDot
{
    [SerializeField] private SpriteRenderer dot;

    private Action<DotData, TypeAction> _connect;
    private DotData _dotData;
    private readonly GameModel _gameModel = GameModel.Instance;

    private Tween _dot, _showDot;
    private Vector3 _scaleDot;
    public void SetDot(DotData dotData, Action<DotData, TypeAction> connect)
    {
        _gameModel.baseDots.Add(this);
        IdDot = dotData.id;
        IdCell = dotData.cell.id;
        _dotData = dotData;
        _connect = connect;
        _scaleDot = Vector3.one * 0.7f * dotData.cell.cellSize / 2f;
        transform.localScale = _scaleDot;
        transform.position = dotData.cell.pos;
        dot.color = dotData.color;
    }

    public void ShowDot()
    {
        gameObject.Show();
        _showDot?.Kill();
        _showDot = transform.DOScale(_scaleDot, 0.5f).From(_scaleDot * 0.2f);
    }

    private void OnMouseDown()
    {
        foreach (var bd in _gameModel.baseDots.Where(bd => bd.IdDot == IdDot))
        {
            bd.AnimDot(TypeAction.Down);
        }

        _connect.Invoke(_dotData, TypeAction.Down);
    }

    private void OnMouseDrag()
    {
        _connect.Invoke(_dotData, TypeAction.Drag);
    }

    private void OnMouseUp()
    {
        foreach (var bd in _gameModel.baseDots.Where(bd => bd.IdDot == IdDot))
        {
            bd.AnimDot(TypeAction.Up);
        }
        _connect.Invoke(_dotData, TypeAction.Up);
    }

    public int IdDot { get; set; }
    public int IdCell { get; set; }
    public bool IsStart { get; set; }
    public void AnimDot(TypeAction typeAction)
    {
        _dot?.Kill();
        _dot = typeAction == TypeAction.Down ? transform.DOScale(_scaleDot * 1.2f, 0.5f) : transform.DOScale(_scaleDot, 0.5f);
    }
}

public enum TypeAction
{
    Down,
    Drag,
    Up
}