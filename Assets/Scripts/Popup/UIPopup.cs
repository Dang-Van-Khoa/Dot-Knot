using System;
using UnityEngine;

[RequireComponent(typeof(AnimPopup))]
public class UIPopup : MonoBehaviour
{
    protected AnimPopup animPopup;

    protected virtual void Start()
    {
        animPopup = GetComponent<AnimPopup>();
    }

    public void OnloadPopupComplete(Action<UIPopup> onLoadComplete)
    {
        onLoadComplete?.Invoke(this);
    }
}