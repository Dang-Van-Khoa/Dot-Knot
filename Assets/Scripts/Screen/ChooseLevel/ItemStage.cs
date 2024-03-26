using System.Collections.Generic;
using EnhancedUI.EnhancedScroller;
using UnityEngine;
using UnityEngine.UI;

public class ItemStage : MonoBehaviour
{
    [SerializeField] private GameObject showLevel, showNotify;
    [SerializeField] private ItemLevel itemLevel;
    [SerializeField] private Transform content;
    [SerializeField] private Text txtStage;
    private readonly GameModel _gameModel = GameModel.Instance;

    public void ShowView(int stage)
    {
        showLevel.SetActive(stage != KnotKey.NotShowMaxStage);
        showNotify.SetActive(stage == KnotKey.NotShowMaxStage);
        if (stage != KnotKey.NotShowMaxStage)
        {
            for (int i = 0; i < GameModel.LevelMaxInStage; i++)
            {
                var objItemLevel = Instantiate(itemLevel, content);
                objItemLevel.ShowView(i);
            }
        }

        txtStage.text = $"STAGE - {stage + 1}";
    }
}