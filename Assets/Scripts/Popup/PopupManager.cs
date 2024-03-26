using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PopupManager : MonoBehaviour
{
    private static PopupManager _instance;

    public static PopupManager Instance
    {
        get
        {
            if (_instance != null) return _instance;
            return _instance = FindObjectOfType<PopupManager>();
        }
    }

    private static List<UIPopup> _POPUPS;

    private void Start()
    {
        _POPUPS = new List<UIPopup>();
        _POPUPS = transform.GetComponentsInChildren<UIPopup>(true).ToList();
    }

    public static void OpenPopup(string namePop, Action<UIPopup> onLoadComplete = null)
    {
        foreach (var p in _POPUPS)
        {
            var np = p.gameObject.name;
            p.gameObject.SetActive(np == namePop);
            if (np != namePop) continue;
            p.OnloadPopupComplete(onLoadComplete);
        }
    }
}