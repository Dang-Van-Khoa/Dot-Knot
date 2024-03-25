using System.Collections.Generic;
using UnityEngine;

public class GameModel : Singleton<GameModel>
{
    public List<BaseLine> baseLines;
    public List<BaseDot> baseDots;

    private const string LevelUnlock = "level_unlock";
    public int LevelShow
    {
        get => PlayerPrefs.HasKey(LevelUnlock) ? PlayerPrefs.GetInt(LevelUnlock) : 0;
        set => PlayerPrefs.SetInt(LevelUnlock, value);
    }
}