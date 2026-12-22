// 작성일: 26.12.21
// 책임: 인게임 흐름을 관리하는 스크립트

using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class InGameFlowManager : MonoBehaviour
{
    [SerializeField] private ViewManager _viewManager;
    [SerializeField] private DiceManager _diceManager;
    [SerializeField] private BoardManager _boardManager;
    [SerializeField] private TurnIndicator _turnIndicator;

    [Space(20)]
    [SerializeField] private EventSO _playerTurnEndEvent;
    [SerializeField] private EventSO _opponentTurnEndEvent;
    [SerializeField] private EventSO _playerArriveGoalEvent;
    [SerializeField] private EventSO _opponentArriveGoalEvent;

    [Space(20)]
    [SerializeField, FormerlySerializedAs("_throwDiceButton")] private Button _endTurnButton;

    private bool _boardGameEnd = false;
    private ETurn _turnTarget = ETurn.PlayerTurn;

    private async void Start()
    {
        // 턴 종료 버튼 이벤트 등록
        _endTurnButton.onClick.AddListener(_diceManager.CancelExtraDice);
        _endTurnButton.gameObject.SetActive(false);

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
            _turnIndicator.Show(_turnTarget);

            switch (_turnTarget)
            {
                case ETurn.PlayerTurn:
                    await PlayerTurn(); break;
                case ETurn.OpponentTurn:
                    await OpponentTurn(); break;
            }
        }
    }

    private async Task PlayerTurn()
    {
        int startIndex = _boardManager.PlayerRoadIndex;

        int diceNum = await _diceManager.RollMainDice();
        await _boardManager.MovePlayerPiece(diceNum);

        // 턴 종료를 누르거나 BACK이 나올 때까지 추가 주사위를 굴릴 수 있다
        while (_boardGameEnd == false)
        {
            _endTurnButton.gameObject.SetActive(true);
            int extraNum = await _diceManager.RollExtraDice();
            _endTurnButton.gameObject.SetActive(false);

            if (extraNum == Dice.Canceled)
            {
                break;
            }
            if (extraNum == Dice.Back)
            {
                await _boardManager.ReturnPlayerPiece(startIndex);
                break;
            }
            await _boardManager.MovePlayerPiece(extraNum);
        }

        _turnTarget = ETurn.OpponentTurn;
        _playerTurnEndEvent.Invoke();
    }

    private async Task OpponentTurn()
    {
        int diceNum = await _diceManager.GetDiceNumber();

        _turnIndicator.TryGlitch(_boardManager.OpponentProgress);
        await _boardManager.MoveOpponentPiece(diceNum);

        _turnTarget = ETurn.PlayerTurn;
        _opponentTurnEndEvent.Invoke();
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