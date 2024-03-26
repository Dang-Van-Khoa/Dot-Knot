using System;
using UnityEngine;
using UnityEngine.UI;

public class Home : BaseScreen
{
    [SerializeField] private Button btnPlay;

    private void Start()
    {
        btnPlay.onClick.AddListener(Onplay);
    }

    private void Onplay()
    {
        ScreenManager.LoadScene(ScreenManager.ChooseLevel, view =>
        {
            var s = view.Cast<ChooseLevel>();
            s.ShowStage();
        });
    }
}