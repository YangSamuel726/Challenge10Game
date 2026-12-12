// 작성일: 26.12.13
// 책임: InGame씬의 게임흐름을 관리하는 스크립트

using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class InGameFlow : MonoBehaviour
{
    [SerializeField] private GameStateController _gameStateController;
    [SerializeField] private Player _player;
    [SerializeField] private BallSpawnTimer _ballSpawnTimer;

    [SerializeField] private string _nextScene;

    private void Start()
    {
        // 플레이어 사망시 게임 상태 End로 변경
        _player.RegisterOnPlayerDead(EndGame);

        StartGame();
    }

    private void StartGame()
    {
        _gameStateController.ChangeGameState(EGameState.IsPlaying);
    }

    private void EndGame()
    {
        _gameStateController.ChangeGameState(EGameState.End);
        _ballSpawnTimer.StopTimer();

        Invoke(nameof(Result), 3f);
    }

    private void Result()
    {
        SceneManager.LoadScene(_nextScene);
    }
}
