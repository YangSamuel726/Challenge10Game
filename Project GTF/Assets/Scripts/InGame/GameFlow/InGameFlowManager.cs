// 작성일: 26.12.21
// 책임: 인게임 흐름을 관리하는 스크립트

using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class InGameFlowManager : MonoBehaviour
{
    [SerializeField] private ViewManager _viewManager;
    [SerializeField] private DiceManager _diceManager;
    [SerializeField] private BoardManager _boardManager;

    [Space(20)]
    [SerializeField] private EventSO _playerTurnEndEvent;
    [SerializeField] private EventSO _opponentTurnEndEvent;
    [SerializeField] private EventSO _playerArriveGoalEvent;
    [SerializeField] private EventSO _opponentArriveGoalEvent;

    [Space(20)]
    [SerializeField] private Button _throwDiceButton;

    private bool _boardGameEnd = false;
    private ETurn _turnTarget = ETurn.PlayerTurn;

    private async void Start()
    {
        // Dice 버튼 이벤트 등록
        _throwDiceButton.onClick.AddListener(PlayerThrowDice);

        // 골 이벤트 등록
        _playerArriveGoalEvent.RegisterEvent(PlayerArriveGoal);
        _opponentArriveGoalEvent.RegisterEvent(OpponentArriveGoal);

        _viewManager.SetViewToBoard();
        await GameFlow();
    }

    private void OnDestroy()
    {
        // 골 이벤트 해지
        _playerArriveGoalEvent.UnregisterEvent(PlayerArriveGoal);
        _opponentArriveGoalEvent.UnregisterEvent(OpponentArriveGoal);
    }

    private async Task GameFlow()
    {
        while (_boardGameEnd == false)
        {
            switch (_turnTarget)
            {
                case ETurn.PlayerTurn:
                    await PlayerTurn(); break;
                case ETurn.OpponentTurn:
                    await OpponentTurn(); break;
            }
        }
    }

    private TaskCompletionSource<bool> _playerThrowDice;
    private async Task PlayerTurn()
    {
        _playerThrowDice = new TaskCompletionSource<bool>();
        await _playerThrowDice.Task;
        _playerThrowDice = null;

        int diceNum = await _diceManager.GetDiceNumber();

        await _boardManager.MovePlayerPiece(diceNum);

        _turnTarget = ETurn.OpponentTurn;
        _playerTurnEndEvent.Invoke();
    }

    private async Task OpponentTurn()
    {
        int diceNum = await _diceManager.GetDiceNumber();

        await _boardManager.MoveOpponentPiece(diceNum);

        _turnTarget = ETurn.PlayerTurn;
        _opponentTurnEndEvent.Invoke();
    }

    public async void PlayerThrowDice()
    {
        if (_playerThrowDice != null)
        {
            _playerThrowDice.SetResult(true);
        }
    }

    private void PlayerArriveGoal()
    {
        _boardGameEnd = true;
    }
    private void OpponentArriveGoal()
    {
        _boardGameEnd = true;
    }
}

public enum ETurn
{
    PlayerTurn,
    OpponentTurn
}