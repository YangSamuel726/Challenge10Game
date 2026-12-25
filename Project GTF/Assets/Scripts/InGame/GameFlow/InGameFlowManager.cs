// 작성일: 26.12.21
// 책임: 인게임 흐름을 관리하는 스크립트
// 게임의 흐름은 프리뷰 - 시작메시지 - 턴게임 - 종료 연출

using System.Threading.Tasks;
using UnityEngine;

public class InGameFlowManager : MonoBehaviour
{
    [SerializeField] private PreviewManager _previewManager;
    [SerializeField] private TurnManager _turnManager;
    [SerializeField] private ViewManager _viewManager;
    [SerializeField] private GameEndTimeline _gameEndTimeline;

    [Space(20), Header("Events")] // 같은 이름의 이벤트가 아닌 흐름을 실행시키는 이벤트를 가져올 것
    [SerializeField] private EventSO _previewEvent;
    [SerializeField] private EventSO _startMessageCardFlow;
    [SerializeField] private EventSO _turnGameStartEvent;
    [SerializeField] private EventSO _endShowEvent;
    [SerializeField] private EventSO _goToTitleEvent;

    private void OnEnable()
    {
        Debug.Log($"[{GetType()}]: OnEnable method called");
        _previewEvent.RegisterEvent(PreviewFlow);
        _startMessageCardFlow.RegisterEvent(StartMessageCardFlow);
        _turnGameStartEvent.RegisterEvent(TurnFlow);
        _endShowEvent.RegisterEvent(EndShowFlow);
        _goToTitleEvent.RegisterEvent(GoToTitle);
    }

    private void Start()
    {
        _viewManager.OnlyPreview();
    }

    private void OnDisable()
    {
        _previewEvent.UnregisterEvent(PreviewFlow);
        _startMessageCardFlow.UnregisterEvent(StartMessageCardFlow);
        _turnGameStartEvent.UnregisterEvent(TurnFlow);
        _endShowEvent.UnregisterEvent(EndShowFlow);
        _goToTitleEvent.UnregisterEvent(GoToTitle);
    }

    private void PreviewFlow()
    {
        _previewManager.PreviewStart();
    }

    private void StartMessageCardFlow()
    {
        _viewManager.OnlyBoardView();
    }

    private async void TurnFlow()
    {
        _viewManager.PlayerBoardView();
        await _turnManager.TurnGame();
    }

    private void EndShowFlow()
    {
        if (_turnManager.Winner == EGameTarget.Player)
        {
            _gameEndTimeline.PlayPlayerWinTimeline();
        }
        else
        {
            _gameEndTimeline.PlayPlayerLoseTimeline();
        }
    }

    private async void GoToTitle()
    {
        await SceneLoader.Instance.LoadSceneAsync(SceneID.Title);
    }
}