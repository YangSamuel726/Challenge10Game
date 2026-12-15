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
    [SerializeField] private InGameResult _inGameResult;

    [Space(20), Header("씬 이름 참조")]
    [SerializeField] private string _titleScene;
    [SerializeField] private string _retryScene;

    private void Start()
    {
        // 플레이어 사망시 게임 상태 End로 변경
        _player.RegisterOnPlayerDead(EndGame);

        _inGameResult.RegisterOnTitle(LoadTitleScene);
        _inGameResult.RegisterOnRetry(LoadRetryScene);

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
        GameInfo result = _gameStateController.GetGameCurrentInfo();
        _inGameResult.ShowResult(result.DodgedBallCount, result.ElapsedTime, result.Score);
    }

    private void LoadTitleScene()
    {
        SceneManager.LoadScene(_titleScene);
    }

    private void LoadRetryScene()
    {
        SceneManager.LoadScene(_retryScene);
    }
}
