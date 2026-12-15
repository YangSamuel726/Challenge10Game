// 작성일: 26.12.09
// 책임: 게임의 점수를 보관하는 스크립트

using UnityEngine;
using UnityEngine.Events;

public class GameScore : MonoBehaviour
{
    [SerializeField] private float _gameScore = 0;
    public float Score => _gameScore;
    [SerializeField] private bool _notifyAtStart = true;

    private bool _canAddScore = true;
    private int _addedCount = 0;
    public int ScoreAddedCount => _addedCount;

    [SerializeField] private UnityEvent<float> _onScoreChanged; // v1: score

    private void Start()
    {
        if (_notifyAtStart)
        {
            _onScoreChanged.Invoke(_gameScore);
        }
    }

    public void AddScore(float score)
    {
        if (_canAddScore == false) { return; }

        _gameScore += score;

        _addedCount++;

        _onScoreChanged.Invoke(_gameScore);
    }

    public void StopAddScore()
    {
        _canAddScore = false;
    }
    public void BeginAddScore()
    {
        _canAddScore = true;
    }
}
