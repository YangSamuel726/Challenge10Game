// 작성일: 26.12.21
// 책임: 보드의 각종 이벤트와 기물 움직임을 관리하는스크립트

using System.Threading.Tasks;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private DiceManager _diceManager;

    [Space(20)]
    [SerializeField] private PieceMovement _playerPiece;
    [SerializeField] private PieceMovement _opponentPiece;

    [Space(20)]
    [SerializeField] private Transform[] _road;
    [SerializeField] private int _playerStartIndex = 0;
    [SerializeField] private int _opponentStartIndex = 8;
    [SerializeField] private Vector3 _roadPosOffset;
    [SerializeField] private float _afterMoveDelay;
    [Tooltip("두 말의 간격이 이 칸 수 이하면 상대가 위기")]
    [SerializeField] private int _dangerDistance = 6;
    private int _currentPlayerRoadIndex;
    private int _currentOpponentRoadIndex;

    public int PlayerRoadIndex => _currentPlayerRoadIndex;

    // 상대 말이 골에 얼마나 가까운지 (0 ~ 1)
    public float OpponentProgress => (float)_currentOpponentRoadIndex / (_road.Length - 1);

    // 상대 말이 moveCount칸 움직이면 골에 도착하는지
    public bool WillOpponentArrive(int moveCount) => _currentOpponentRoadIndex + moveCount >= _road.Length - 1;

    // 상대 말이 moveCount칸 움직이면 해당 진행도(0 ~ 1)에 처음 닿거나 넘어가는지
    public bool WillOpponentPass(float progress, int moveCount)
    {
        float passIndex = progress * (_road.Length - 1);
        return _currentOpponentRoadIndex < passIndex && _currentOpponentRoadIndex + moveCount >= passIndex;
    }

    // 맵의 절반을 넘기 전에 플레이어에게 따라잡히기 직전인지
    public bool IsOpponentInDanger => OpponentProgress < 0.5f && _currentOpponentRoadIndex - _currentPlayerRoadIndex <= _dangerDistance;

    [Space(20)]
    [SerializeField] private EventSO _playerArriveEvent;
    [SerializeField] private EventSO _opponentArriveEvent;

    private void Start()
    {
        // 시작 칸 기준으로 두 기물의 위치 초기화
        _currentPlayerRoadIndex = _playerStartIndex;
        _currentOpponentRoadIndex = _opponentStartIndex;

        _playerPiece.transform.position = _road[_currentPlayerRoadIndex].position + _roadPosOffset;
        _opponentPiece.transform.position = _road[_currentOpponentRoadIndex].position + _roadPosOffset;
    }

    public async Task MovePlayerPiece(int moveCount)
    {
        if (moveCount <= 0)
        {
            Debug.LogWarning($"[{GetType()}]: Invalid MoveCount");
            return;
        }


        for (int i = 0; i < moveCount; i++)
        {
            Vector3 startPos = _road[_currentPlayerRoadIndex].position + _roadPosOffset;
            Vector3 endPos = _road[_currentPlayerRoadIndex + 1].position + _roadPosOffset;
            _currentPlayerRoadIndex++;

            await _playerPiece.Move(startPos, endPos);
            await Awaitable.WaitForSecondsAsync(_afterMoveDelay);

            // 상대 말을 따라잡으면 이벤트 발생 (상대가 항상 앞에 있어 골보다 먼저 걸림)
            if (_currentPlayerRoadIndex >= _currentOpponentRoadIndex)
            {
                _playerArriveEvent.Invoke();
                return;
            }
        }
    }

    // 플레이어 말을 지정한 칸까지 되돌린다
    public async Task ReturnPlayerPiece(int roadIndex)
    {
        while (_currentPlayerRoadIndex > roadIndex)
        {
            Vector3 startPos = _road[_currentPlayerRoadIndex].position + _roadPosOffset;
            Vector3 endPos = _road[_currentPlayerRoadIndex - 1].position + _roadPosOffset;
            _currentPlayerRoadIndex--;

            await _playerPiece.Move(startPos, endPos);
        }
    }

    public async Task MoveOpponentPiece(int moveCount)
    {
        if (moveCount <= 0)
        {
            Debug.LogWarning($"[{GetType()}]: Invalid MoveCount");
            return;
        }


        for (int i = 0; i < moveCount; i++)
        {
            Vector3 startPos = _road[_currentOpponentRoadIndex].position + _roadPosOffset;
            Vector3 endPos = _road[_currentOpponentRoadIndex + 1].position + _roadPosOffset;
            _currentOpponentRoadIndex++;

            await _opponentPiece.Move(startPos, endPos);
            await Awaitable.WaitForSecondsAsync(_afterMoveDelay);

            // 움직임이 끝난 현재 칸이 도착 지점이면 이벤트 발생
            if (_currentOpponentRoadIndex >= _road.Length - 1)
            {
                _opponentArriveEvent.Invoke();
                return;
            }
        }
    }
}
