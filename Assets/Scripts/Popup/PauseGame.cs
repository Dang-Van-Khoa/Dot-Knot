using UnityEngine;
using UnityEngine.UI;

public class PauseGame : UIPopup
{
    [SerializeField] private Button btnHome, btnContinue, btnReload;
    private readonly GameModel _gameModel = GameModel.Instance;
    protected override void Start()
    {
        base.Start();
        btnHome.onClick.AddListener(BackHome);
        btnReload.onClick.AddListener(Reload);
    }

    private void BackHome()
    {
        animPopup.OnClose();
        ScreenManager.LoadScene(ScreenManager.Home, view =>
        {
            var s = view.Cast<Home>();
            s.ShowAnim();
        });
    }

    private void Reload()
    {
        animPopup.OnClose();
        Signals.Get<LevelShowSignals>().Dispatch(_gameModel.LevelShow + _gameModel.StageShow * GameModel.LevelMaxInStage);
    }
}