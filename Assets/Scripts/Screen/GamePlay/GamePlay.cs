using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlay : BaseScreen
{
    [SerializeField] private Text txtTime, txtLevel;
    [SerializeField] private Button btnPause;
    
    private readonly LevelShowSignals _levelShowSignals = Signals.Get<LevelShowSignals>();
    private readonly GameModel _gameModel = GameModel.Instance;
    private long _time;
    private Coroutine _crTimeCount;

    private void Start()
    {
        btnPause.onClick.AddListener(OpenPopupPause);
    }

    private void OnEnable()
    {
        _levelShowSignals.AddListener(ShowView);
    }

    private void OnDisable()
    {
        _levelShowSignals.RemoveListener(ShowView);
    }
    public void ShowView(int level)
    {
        _time = 0;
        txtLevel.text = $"LEVEL {level - _gameModel.StageShow * GameModel.LevelMaxInStage + 1}";
        if(_crTimeCount != null) StopCoroutine(_crTimeCount);
        _crTimeCount = StartCoroutine(_time.StartCountTimer(UpdateTime));
    }
    
    private void UpdateTime(long time)
    {
        _gameModel.timeUseInLevel = time;
        txtTime.text = StringUtils.FormatTimeLeft(time);
    }

    private void OpenPopupPause()
    {
        PopupManager.OpenPopup(PopupId.PausePopup);
    }
}