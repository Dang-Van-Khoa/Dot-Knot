using System;
using UnityEngine;

public class BaseScreen : MonoBehaviour
{
    public void LoadSceneComplete(Action<BaseScreen> loadComplete)
    {
        loadComplete.Invoke(this);
    }
}