// 작성일: 26.12.09
// 책임: 게임 상태를 가지고 변경사항을 전파하는 클래스

using UnityEngine;
using UnityEngine.Events;

public class GameStateController : MonoBehaviour
{
    [SerializeField] private GameScore _gameScore;
    [SerializeField] private GamePlayingTimer _gameTimer;


    [SerializeField] private UnityEvent _onGameStateIsPlaying;
    [SerializeField] private UnityEvent _onGameStateIsEnd;

    public void ChangeGameState(EGameState nextState)
    {
        if (nextState == EGameState.IsPlaying)
        {
            _onGameStateIsPlaying?.Invoke();
        }
        else if (nextState == EGameState.End)
        {
            _onGameStateIsEnd?.Invoke();
        }
    }

    public GameInfo GetGameCurrentInfo()
    {
        return new GameInfo(_gameScore.ScoreAddedCount, _gameTimer.ElapsedGameTime, _gameScore.Score);
    }
}

public struct GameInfo
{
    public readonly int DodgedBallCount;
    public readonly float ElapsedTime;
    public readonly float Score;

    public GameInfo(int dodgedBallCount, float elapsedTime, float score)
    {
        DodgedBallCount = dodgedBallCount;
        ElapsedTime = elapsedTime;
        Score = score;
    }
}

public enum EGameState
{
    Ready,
    IsPlaying,
    End,
    Paused
}
