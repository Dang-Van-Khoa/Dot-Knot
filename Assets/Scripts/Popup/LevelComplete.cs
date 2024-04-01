using System;
using UnityEngine;
using UnityEngine.UI;

public class LevelComplete : UIPopup
{
    [SerializeField] private Button btnConfirm, btnClose, btnBgClose;
    
    private Action _confirm, _close;

    protected override void Start()
    {
        base.Start();
        
        btnConfirm.onClick.AddListener(ConfirmClick);
        btnClose.onClick.AddListener(CloseClick);
        btnBgClose.onClick.AddListener(CloseClick);
    }

    public void Confirm(Action confirm)
    {
        _confirm = confirm;
        Signals.Get<LevelShowSignals>().Dispatch(GameModel.Instance.LevelShow + GameModel.Instance.StageShow * GameModel.LevelMaxInStage);
    }
    
    public void Close(Action close)
    {
        _close = close;
    }

    private void ConfirmClick()
    {
        animPopup.OnClose();
        _confirm?.Invoke();
    }

    private void CloseClick()
    {
        animPopup.OnClose();
        _close?.Invoke();
    }
}