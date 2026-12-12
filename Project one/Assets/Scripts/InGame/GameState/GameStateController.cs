// 작성일: 26.12.09
// 책임: 게임 상태를 가지고 변경사항을 전파하는 클래스

using UnityEngine;
using UnityEngine.Events;

public class GameStateController : MonoBehaviour
{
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
}

public enum EGameState
{
    Ready,
    IsPlaying,
    End,
    Paused
}
