// 작성일: 26.12.09
// 책임: 게임의 흐름 상태를 가지고 변경사항을 전파하는 클래스

using UnityEngine;
using UnityEngine.Events;

public class GameFlowController : MonoBehaviour
{
    [SerializeField] private EGameFlowState _currentState;
    public EGameFlowState CurrentState => _currentState;
    [SerializeField] private bool _notifyAtStart = true;

    [SerializeField] private UnityEvent<EGameFlowState> _onGameFlowStateChanged;

    private void Start()
    {
        if (_notifyAtStart == true)
        {
            _onGameFlowStateChanged.Invoke(_currentState);
        }

        ChangeGameFlow(EGameFlowState.IsPlaying);
    }

    public void ChangeGameFlow(EGameFlowState nextState)
    {
        _currentState = nextState;
        _onGameFlowStateChanged.Invoke(_currentState);
    }
}

public enum EGameFlowState
{
    Ready,
    IsPlaying,
    End,
    Paused
}
