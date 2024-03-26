using System;
using System.Linq;
using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    private static ScreenManager _instance;

    public static ScreenManager Instance
    {
        get
        {
            if (_instance != null) return _instance;
            return _instance = FindObjectOfType<ScreenManager>();
        }
    }

    private static BaseScreen[] _SCREEN;
    
    public const string Home = "Home";
    public const string ChooseLevel = "ChooseLevel";
    public const string GamePlay = "GamePlay";

    private void Start()
    {
        _SCREEN = GetComponentsInChildren<BaseScreen>(true).ToArray();
    }

    public static void LoadScene(string sceneName, Action<BaseScreen> onLoadComplete = null)
    {
        foreach (var s in _SCREEN)
        {
            Debug.Log(s.gameObject.name);
            s.gameObject.SetActive(s.gameObject.name == sceneName);
            if(s.gameObject.name != sceneName) continue;
            s.LoadSceneComplete(onLoadComplete);
        }
    }
}