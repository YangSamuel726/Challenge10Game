// 작성일: 26.12.09
// 책임: 게임 점수 이벤트를 받아서 점수UI를 갱신하는 클래스

using TMPro;
using UnityEngine;

public class GameScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreUI;

    public void GameScoreChanged(float changedScore)
    {
        _scoreUI.SetText("Score: {0:1}", changedScore);
    }
}
