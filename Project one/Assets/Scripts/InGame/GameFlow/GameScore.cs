// 작성일: 26.12.09
// 책임: 게임의 점수를 보관하는 스크립트

using UnityEngine;
using UnityEngine.Events;

public class GameScore : MonoBehaviour
{
    [SerializeField] private int _gameScore = 0;
    public int Score => _gameScore;
    [SerializeField] private bool _notifyAtStart = true;

    [SerializeField] private UnityEvent<int> _onScoreChanged; // v1: score

    private void Start()
    {
        if (_notifyAtStart)
        {
            _onScoreChanged.Invoke(_gameScore);
        }
    }

    public void AddScore(int score)
    {
        _gameScore += score;

        _onScoreChanged.Invoke(_gameScore);
    }
}
