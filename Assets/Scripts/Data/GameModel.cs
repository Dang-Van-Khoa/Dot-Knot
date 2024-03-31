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
                }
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
                CurrentLevel++;
                if (CurrentLevel > LevelMaxInStage)
                {
                    CurrentLevel = 0;
                    StageShow++;
                }
            }
        }
    }

    public int StageShowView => Mathf.Min(CurrentStage + 30, maxStage);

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

    private Stage _stage;
    public Stage Stage => _stage = new Stage(_levelData);
}