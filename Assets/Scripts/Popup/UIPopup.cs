using System;
using UnityEngine;

[RequireComponent(typeof(AnimPopup))]
public class UIPopup : MonoBehaviour
{
    private AnimPopup _animPopup;

    private void Start()
    {
        _animPopup = GetComponent<AnimPopup>();
    }

    public void Close()
    {
        _animPopup.OnClose();
    }
}