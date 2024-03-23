using System;
using System.Collections.Generic;
using UnityEngine;

public class Dot : MonoBehaviour, BaseDot
{
    [SerializeField] private SpriteRenderer dot;

    private Action<DotData, TypeAction> _connect;
    private DotData _dotData;
    private readonly GameModel _gameModel = GameModel.Instance;
    public void ShowDot(DotData dotData, Action<DotData, TypeAction> connect)
    {
        _gameModel.baseDots.Add(this);
        IdDot = dotData.id;
        IdCell = dotData.cell.id;
        _dotData = dotData;
        _connect = connect;
        transform.localScale = Vector3.one * 0.7f * dotData.cell.cellSize / 2f;
        transform.position = dotData.cell.pos;
        dot.color = dotData.color;
    }

    private void OnMouseDown()
    {
        _connect.Invoke(_dotData, TypeAction.Down);
    }

    private void OnMouseDrag()
    {
        _connect.Invoke(_dotData, TypeAction.Drag);
    }

    private void OnMouseExit()
    {
        _connect.Invoke(_dotData, TypeAction.Exit);
    }

    public int IdDot { get; set; }
    public int IdCell { get; set; }
    public bool IsStart { get; set; }
}

public enum TypeAction
{
    Down,
    Drag,
    Exit
}