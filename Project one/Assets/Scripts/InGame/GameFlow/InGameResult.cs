// 작성일: 26.12.15
// 책임: 인게임 정보를 받아서 결과UI에 띄우고, 결과 화면의 버튼 입력을 이벤트로 알리는 스크립트

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InGameResult : MonoBehaviour
{
    [Header("Result UI")]
    [SerializeField] private GameObject _resultUI;
    [SerializeField] private TextMeshProUGUI _dodgedBallCountText;
    [SerializeField] private TextMeshProUGUI _elapsedTimeText;
    [SerializeField] private TextMeshProUGUI _scoreText;

    [Header("Buttons")]
    [SerializeField] private Button _titleButton;
    [SerializeField] private Button _retryButton;

    [Header("Events")]
    [SerializeField] private UnityEvent _onTitle;
    [SerializeField] private UnityEvent _onRetry;

    private void Start()
    {
        _titleButton.onClick.AddListener(InvokeTitle);
        _retryButton.onClick.AddListener(InvokeRetry);
    }

    public void ShowResult(int dodgedBallCount, float elapsedTime, float score)
    {
        _dodgedBallCountText.SetText("{0}", dodgedBallCount);
        _elapsedTimeText.SetText("{0:2}s", elapsedTime);
        _scoreText.SetText("{0}", score);

        _resultUI.SetActive(true);
    }

    public void RegisterOnTitle(UnityAction action)
    {
        _onTitle.AddListener(action);
    }

    public void RegisterOnRetry(UnityAction action)
    {
        _onRetry.AddListener(action);
    }

    private void InvokeTitle()
    {
        _onTitle.Invoke();
    }

    private void InvokeRetry()
    {
        _onRetry.Invoke();
    }
}
