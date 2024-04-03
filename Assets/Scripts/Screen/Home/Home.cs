using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Home : BaseScreen
{
    [SerializeField] private Button btnPlay, btnDailyChallenge, btnMoreGame;
    [SerializeField] private RectTransform sideLeft, sideRight;
    private Sequence _animBtnPlay, _animDailyChallenge, _animMoreGame, _animSideLeft, _aniSideRight;

    private void Start()
    {
        btnPlay.onClick.AddListener(Onplay);
        ShowAnim();
    }

    public void ShowAnim()
    {
        _animBtnPlay?.Kill();
        _animBtnPlay = DOTween.Sequence()
            .Append(btnPlay.transform.DOScale(1.15f, 0.3f).From(1).SetLoops(2, LoopType.Yoyo))
            .Append(btnPlay.transform.DOScale(1.1f, 0.3f).From(1).SetLoops(2, LoopType.Yoyo))
            .Append(btnPlay.transform.DOScale(1.05f, 0.3f).From(1).SetLoops(2, LoopType.Yoyo))
            .AppendInterval(1f)
            .Append(btnPlay.transform.DOScale(1.2f, 1f).From(1).SetLoops(-1, LoopType.Yoyo));
        
        _animDailyChallenge?.Kill();
        _animDailyChallenge = DOTween.Sequence()
            .Append(btnDailyChallenge.transform.DOScale(1.15f, 0.3f).From(1).SetLoops(2, LoopType.Yoyo))
            .Append(btnDailyChallenge.transform.DOScale(1.1f, 0.3f).From(1).SetLoops(2, LoopType.Yoyo))
            .Append(btnDailyChallenge.transform.DOScale(1.05f, 0.3f).From(1).SetLoops(2, LoopType.Yoyo));
        
        _animMoreGame?.Kill();
        _animMoreGame = DOTween.Sequence()
            .Append(btnMoreGame.transform.DOScale(1.15f, 0.3f).From(1).SetLoops(2, LoopType.Yoyo))
            .Append(btnMoreGame.transform.DOScale(1.1f, 0.3f).From(1).SetLoops(2, LoopType.Yoyo))
            .Append(btnMoreGame.transform.DOScale(1.05f, 0.3f).From(1).SetLoops(2, LoopType.Yoyo));
        
        _animSideLeft?.Kill();
        _animSideLeft = DOTween.Sequence()
            .Append(sideLeft.DOAnchorPosX(-132f, 0.5f).From(new Vector2(-264f, sideLeft.anchoredPosition.y)).SetLoops(3, LoopType.Yoyo))
            .Append(sideLeft.DOAnchorPosX(-176f, 0.3f).From(new Vector2(-132f, sideLeft.anchoredPosition.y)).SetLoops(2, LoopType.Yoyo))
            .Append(sideLeft.DOAnchorPosX(-154f, 0.3f).From(new Vector2(-132f, sideLeft.anchoredPosition.y)).SetLoops(2, LoopType.Yoyo));
        
        _aniSideRight?.Kill();
        _aniSideRight = DOTween.Sequence()
            .Append(sideRight.DOAnchorPosX(132f, 0.5f).From(new Vector2(264f, sideRight.anchoredPosition.y)).SetLoops(3, LoopType.Yoyo))
            .Append(sideRight.DOAnchorPosX(176f, 0.3f).From(new Vector2(132f, sideRight.anchoredPosition.y)).SetLoops(2, LoopType.Yoyo))
            .Append(sideRight.DOAnchorPosX(154f, 0.3f).From(new Vector2(132f, sideRight.anchoredPosition.y)).SetLoops(2, LoopType.Yoyo));
    }

    private void Onplay()
    {
        _animDailyChallenge?.Kill();
        _animMoreGame?.Kill();
        _animSideLeft?.Kill();
        _aniSideRight?.Kill();
        _animBtnPlay?.Kill();
        _animBtnPlay = DOTween.Sequence().Join(btnPlay.transform.DOScale(0f, 0.3f))
            .Join(btnDailyChallenge.transform.DOScale(0f, 0.3f))
            .Join(btnMoreGame.transform.DOScale(0f, 0.3f))
            .Join(sideLeft.DOAnchorPosX(-264f, 0.5f).From(new Vector2(-132f, sideLeft.anchoredPosition.y)))
            .Join(sideRight.DOAnchorPosX(264f, 0.5f).From(new Vector2(132f, sideLeft.anchoredPosition.y)))
            .AppendCallback(() =>
            {
                ScreenManager.LoadScene(ScreenManager.ChooseLevel, view =>
                {
                    var s = view.Cast<ChooseLevel>();
                    s.ShowStage();
                });
            });
    }
}