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
    [SerializeField] private Transform[] _playerRoad;
    [SerializeField] private Transform[] _opponentRoad;
    [SerializeField] private Vector3 _roadPosOffset;
    [SerializeField] private float _afterMoveDelay;
    private int _currentPlayerRoadIndex = 0;
    private int _currentOpponentRoadIndex = 0;

    [Space(20)]
    [SerializeField] private EventSO _playerArriveEvent;
    [SerializeField] private EventSO _opponentArriveEvent;

    public async Task MovePlayerPiece(int moveCount)
    {
        if (moveCount <= 0)
        {
            Debug.LogWarning($"[{GetType()}]: Invalid MoveCount");
            return;
        }


        for (int i = 0; i < moveCount; i++)
        {
            Vector3 startPos = _playerRoad[_currentPlayerRoadIndex].position + _roadPosOffset;
            Vector3 endPos = _playerRoad[_currentPlayerRoadIndex + 1].position + _roadPosOffset;
            _currentPlayerRoadIndex++;

            await _playerPiece.Move(startPos, endPos);
            await Awaitable.WaitForSecondsAsync(_afterMoveDelay);

            // 움직임이 끝난 현재 칸이 도착 지점이면 이벤트 발생
            if (_currentPlayerRoadIndex >= _playerRoad.Length - 1)
            {
                _playerArriveEvent.Invoke();
                return;
            }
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
            Vector3 startPos = _opponentRoad[_currentOpponentRoadIndex].position + _roadPosOffset;
            Vector3 endPos = _opponentRoad[_currentOpponentRoadIndex + 1].position + _roadPosOffset;
            _currentOpponentRoadIndex++;

            await _opponentPiece.Move(startPos, endPos);
            await Awaitable.WaitForSecondsAsync(_afterMoveDelay);

            // 움직임이 끝난 현재 칸이 도착 지점이면 이벤트 발생
            if (_currentOpponentRoadIndex >= _opponentRoad.Length - 1)
            {
                _opponentArriveEvent.Invoke();
                return;
            }
        }
    }
}
