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
    [SerializeField] private LampFlicker _lampFlicker;
    [Tooltip("상대가 이 진행도(0 ~ 1)를 넘을 때마다 표시등이나 전등이 고장 난다")]
    [SerializeField] private float[] _glitchProgresses = { 0.25f, 0.35f, 0.5f, 0.65f, 0.85f };

    [Space(20)]
    [SerializeField] private EventSO _playerTurnEndEvent;
    [SerializeField] private EventSO _opponentTurnEndEvent;
    [SerializeField] private EventSO _playerArriveGoalEvent;
    [SerializeField] private EventSO _opponentArriveGoalEvent;
    [SerializeField] private EventSO _turnGameEndEvent;

    [Space(20)]
    [SerializeField] private Button _endTurnButton;

    // _glitchProgresses와 같은 순서. true면 전등, false면 표시등
    private bool[] _isLampGlitch;
    private bool _boardGameEnd = false;
    private ETurn _turnTarget = ETurn.PlayerTurn;
    private EGameTarget _winner = EGameTarget.None;
    public EGameTarget Winner => _winner;


    private async void Start()
    {
        // 턴 종료 버튼 이벤트 등록
        _endTurnButton.onClick.AddListener(_diceManager.CancelExtraDice);
        _endTurnButton.gameObject.SetActive(false);

        PickGlitches();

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

        PlayGlitch(diceNum);

        _approachSound.StartWalk();
        await _boardManager.MoveOpponentPiece(diceNum);
        _approachSound.StopWalk();

        _turnTarget = ETurn.PlayerTurn;
        _opponentTurnEndEvent.Invoke();
    }

    // 구간마다 고장 날 조명을 랜덤으로 정한다. 표시등과 전등이 최소 한 번씩은 나온다
    private void PickGlitches()
    {
        _isLampGlitch = new bool[_glitchProgresses.Length];
        for (int i = 0; i < _isLampGlitch.Length; i++)
        {
            _isLampGlitch[i] = Random.value < 0.5f;
        }

        // 모두 같은 조명이면 하나를 골라 바꾼다
        if (_isLampGlitch.Length > 1 && System.Array.TrueForAll(_isLampGlitch, isLamp => isLamp == _isLampGlitch[0]))
        {
            int index = Random.Range(0, _isLampGlitch.Length);
            _isLampGlitch[index] = !_isLampGlitch[index];
        }
    }

    private void PlayGlitch(int moveCount)
    {
        // 도착이 확정된 순간에는 둘 다 고장 난다
        if (_boardManager.WillOpponentArrive(moveCount))
        {
            _turnIndicator.Glitch();
            _lampFlicker.Flicker();
            return;
        }

        for (int i = 0; i < _glitchProgresses.Length; i++)
        {
            if (_boardManager.WillOpponentPass(_glitchProgresses[i], moveCount) == false)
            {
                continue;
            }

            if (_isLampGlitch[i])
            {
                _lampFlicker.Flicker();
            }
            else
            {
                _turnIndicator.Glitch();
            }
        }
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