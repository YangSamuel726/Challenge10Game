// 작성일: 26.12.09
// 책임: 게임 진행 시간을 받아서 UI에 표시하는 클래스

using TMPro;
using UnityEngine;

public class ElapsedTimeUI : MonoBehaviour
{
    [SerializeField] private GamePlayingTimer _gameTimer;
    [SerializeField] private TextMeshProUGUI _timeText;

    private void Update()
    {
        _timeText.SetText($"Time: {_gameTimer.ElapsedGameTime:F2}");
        // _timeText.SetText("Time: {0:2}", _gameTimer.ElapsedGameTime);
    }
}
