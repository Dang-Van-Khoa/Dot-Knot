using System.Collections.Generic;
using UnityEngine;

public class GameModel : Singleton<GameModel>
{
    public List<BaseLine> baseLines;
    public List<BaseDot> baseDots;

    private const string LevelUnlock = "level_unlock";
    private const string StageUnlock = "Stage_unlock";
    private const string GameData = "level_data_complete";
    public const int LevelMaxInStage = 30;

    public int maxStage;
    public int totalLevel;
    private int _currentStage = -1;
    public int CurrentStage
    {
        get => _currentStage < 0 ? PlayerPrefs.GetInt(StageUnlock,0) : _currentStage;
        set
        {
            _currentStage = value;
            PlayerPrefs.SetInt(StageUnlock, _currentStage);
        }
    }
    private int _currentLevel = -1;
    public int CurrentLevel
    {
        get => _currentLevel < 0 ? PlayerPrefs.GetInt(LevelUnlock,0) : _currentLevel;
        set
        {
            _currentLevel = value;
            PlayerPrefs.SetInt(LevelUnlock, _currentLevel);
        }
    }
    
    private int _stageShow;
    public int StageShow
    {
        get => _stageShow;
        set
        {
            _stageShow = value;
            if (_stageShow > CurrentStage)
            {
                CurrentStage++;
                if (CurrentStage > maxStage)
                {
                    CurrentLevel = maxStage;
                    return;
                }
                var currentStage = new StageComplete
                {
                    stage = CurrentStage,
                    levelInStageComplete = new List<LevelInStageComplete>()
                };
                _stageData = new StageData(LevelData);
                _stageData.stageCompletes.Add(currentStage);
                LevelData = _stageData.ToJson();
            }
        }
    }

    private int _levelShow;
    public int LevelShow
    {
        get => _levelShow;
        set
        {
            _levelShow = value;
            if (_levelShow > CurrentLevel)
            {
                var levelComplete = new LevelInStageComplete(CurrentLevel, timeUseInLevel);
                _stageData = new StageData(LevelData);
                _stageData.stageCompletes.Find(s => s.stage == CurrentStage).levelInStageComplete.Add(levelComplete);
                LevelData = _stageData.ToJson();
                Debug.Log($"data game: {LevelData}");
                CurrentLevel++;
                if (CurrentLevel > LevelMaxInStage)
                {
                    CurrentLevel = 0;
                    StageShow++;
                }
            }
        }
    }

    public int StageShowView => Mathf.Min(CurrentStage + KnotKey.StageShow, maxStage);

    private string _levelData = "";
    public string LevelData
    {
        get => _levelData == "" ? PlayerPrefs.GetString(GameData, "") : _levelData;
        set
        {
            _levelData = value;
            PlayerPrefs.SetString(GameData, _levelData);
        }
    }

    private StageData _stageData;
    public StageData StageData => _stageData = new StageData(LevelData);
    public long timeUseInLevel;
}