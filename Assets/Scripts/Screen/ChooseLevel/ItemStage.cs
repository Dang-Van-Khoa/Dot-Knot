using System.Collections.Generic;
using EnhancedUI.EnhancedScroller;
using UnityEngine;
using UnityEngine.UI;

public class ItemStage : EnhancedScrollerCellView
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
        content.DestroyChildren();
        if (stage != KnotKey.NotShowMaxStage)
        {
            for (int i = 0; i < LevelInStage(); i++)
            {
                var objItemLevel = Instantiate(itemLevel, content);
                objItemLevel.ShowView(i, stage);
            }
            Debug.Log(LevelInStage());
        }

        //txtStage.text = $"STAGE - {stage + 1}";
    }

    private int LevelInStage()
    {
        return _gameModel.CurrentStage < _gameModel.maxStage ? GameModel.LevelMaxInStage : _gameModel.totalLevel;
    }
}