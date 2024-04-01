using System;
using UnityEngine;
using UnityEngine.UI;

public class ItemLevel : MonoBehaviour
{
    [SerializeField] private Text txtLevel, txtTime;
    [SerializeField] private Image imgBgTime, imgCircle;
    [SerializeField] private Button btnChooseLevel;
    
    private readonly GameModel _gameModel = GameModel.Instance;
    private int _level, _stage;

    private void Start()
    {
        btnChooseLevel.onClick.AddListener(OnChooseLevel);
    }

    public void ShowView(int level, int stage)
    {
        _stage = stage;
        _level = level + stage * GameModel.LevelMaxInStage;
        txtLevel.text = $"{level + 1}";
        imgBgTime.Hide();
        if (stage < _gameModel.CurrentStage)
        {
            SetTimeInLevel(level, stage);
            imgCircle.color = Color.white;
        }

        if (stage == _gameModel.CurrentStage && level < _gameModel.CurrentLevel)
        {
            SetTimeInLevel(level, stage);
        }
        imgCircle.color = level == _gameModel.CurrentLevel && stage == _gameModel.CurrentStage ? Color.red : Color.white;
    }

    private void SetTimeInLevel(int level, int stage)
    {
        imgBgTime.Show();
        var time = _gameModel.StageData.stageCompletes.Find(s => s.stage == stage).levelInStageComplete
            .Find(l => l.level == level).time;
        txtTime.text = StringUtils.FormatTimeLeft(time);
    }

    private void OnChooseLevel()
    {
        Debug.Log(_level);
        if(_level <= _gameModel.CurrentLevel + _stage * GameModel.LevelMaxInStage)
        {
            Signals.Get<LevelShowSignals>().Dispatch(_level);
            ScreenManager.LoadScene(ScreenManager.GamePlay, view =>
            {
                var s = view.Cast<GamePlay>();
                s.ShowView(_level);
            });
        }
    }
}