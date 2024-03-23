using System;
using System.Collections.Generic;
using UnityEngine;

public class Dot : MonoBehaviour
{
    [SerializeField] private SpriteRenderer dot;

    private Action<DotData, TypeAction> _connect;
    private DotData _dotData;
    public void ShowDot(DotData dotData, Action<DotData, TypeAction> connect)
    {
        _dotData = dotData;
        _connect = connect;
        transform.position = dotData.cell.pos;
        dot.color = dotData.color;
        Debug.Log(dotData.id);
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
}

public enum TypeAction
{
    Down,
    Drag,
    Exit
}