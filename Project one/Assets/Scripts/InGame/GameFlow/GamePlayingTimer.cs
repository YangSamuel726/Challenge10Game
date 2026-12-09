// 작성일: 26.12.09
// 책임: 게임 흐름을 받아 게임 시간을 관리하는 클래스

using UnityEngine;

public class GamePlayingTimer : MonoBehaviour
{
    [SerializeField] private float _elapsedGameTime = 0;
    public float ElapsedGameTime => _elapsedGameTime;
    [SerializeField] private bool _isRunning = false;
    public bool IsRunning => _isRunning;

    private void Update()
    {
        if (_isRunning == true)
        {
            _elapsedGameTime += Time.deltaTime;
        }
    }

    public void PauseTime()
    {
        _isRunning = false;
    }

    public void ResumeTime()
    {
        _isRunning = true;
    }

    public void GameFlowStateChanged(EGameFlowState changedState)
    {
        if (changedState == EGameFlowState.IsPlaying)
        {
            ResumeTime();
        }
        else
        {
            PauseTime();
        }
    }
}
