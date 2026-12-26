// 작성일: 26.12.21
// 책임: 시작된 인게임의 턴을 관리하는 스크립트

using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class TurnManager : MonoBehaviour
{
    [SerializeField] private DiceManager _diceManager;
    [SerializeField] private BoardManager _boardManager;
    [SerializeField] private TurnIndicator _turnIndicator;
    [SerializeField] private ApproachSound _approachSound;

    [Space(20)]
    [SerializeField] private EventSO _playerTurnEndEvent;
    [SerializeField] private EventSO _opponentTurnEndEvent;
    [SerializeField] private EventSO _playerArriveGoalEvent;
    [SerializeField] private EventSO _opponentArriveGoalEvent;
    [SerializeField] private EventSO _turnGameEndEvent;

    [Space(20)]
    [SerializeField] private Button _endTurnButton;

    private bool _boardGameEnd = false;
    private ETurn _turnTarget = ETurn.PlayerTurn;
    private EGameTarget _winner = EGameTarget.None;
    public EGameTarget Winner => _winner;


    private async void Start()
    {
        // 턴 종료 버튼 이벤트 등록
        _endTurnButton.onClick.AddListener(_diceManager.CancelExtraDice);
        _endTurnButton.gameObject.SetActive(false);

        // 골 이벤트 등록
        _playerArriveGoalEvent.RegisterEvent(PlayerArriveGoal);
        _opponentArriveGoalEvent.RegisterEvent(OpponentArriveGoal);
    }

    private void OnDestroy()
    {
        // 골 이벤트 해지
        _playerArriveGoalEvent.UnregisterEvent(PlayerArriveGoal);
        _opponentArriveGoalEvent.UnregisterEvent(OpponentArriveGoal);
    }

    public async Task TurnGame()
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
        int diceNum = await _diceManager.GetDiceNumber(_boardManager.IsOpponentInDanger);

        // 상대의 도착이 확정된 순간을 표시등 고장으로 알린다
        if (_boardManager.WillOpponentArrive(diceNum))
        {
            _turnIndicator.Glitch();
        }

        _approachSound.StartWalk();
        await _boardManager.MoveOpponentPiece(diceNum);
        _approachSound.StopWalk();

        _turnTarget = ETurn.PlayerTurn;
        _opponentTurnEndEvent.Invoke();
    }

    private void PlayerArriveGoal()
    {
        _boardGameEnd = true;
        _winner = EGameTarget.Player;
        _turnGameEndEvent.Invoke();

    }
    private void OpponentArriveGoal()
    {
        _boardGameEnd = true;
        _winner = EGameTarget.Opponent;
        _turnGameEndEvent.Invoke();
    }
}

public enum ETurn
{
    None,
    PlayerTurn,
    OpponentTurn
}

public enum EGameTarget
{
    None,
    Player,
    Opponent
}