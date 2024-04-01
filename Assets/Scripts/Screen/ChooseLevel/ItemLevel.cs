using System;
using UnityEngine;
using UnityEngine.UI;

public class ItemLevel : MonoBehaviour
{
    [SerializeField] private Text txtLevel, txtTime;
    [SerializeField] private Image imgBgTime;
    [SerializeField] private Button btnChooseLevel;
    
    private readonly GameModel _gameModel = GameModel.Instance;
    private int _level;

    private void Start()
    {
        btnChooseLevel.onClick.AddListener(OnChooseLevel);
    }

    public void ShowView(int level, int stage)
    {
        _level = level + stage * 30;
        txtLevel.text = $"{level + 1}";
        imgBgTime.Hide();
        if (stage < _gameModel.CurrentStage)
        {
            SetTimeInLevel(level, stage);
        }

        if (stage == _gameModel.CurrentStage && level < _gameModel.CurrentLevel)
        {
            SetTimeInLevel(level, stage);
        }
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
        Signals.Get<ChooseLevelClick>().Dispatch(_level);
    }
}