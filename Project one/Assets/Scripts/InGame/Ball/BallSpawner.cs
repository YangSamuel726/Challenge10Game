// 작성일: 26.12.08
// 책임: 공을 정해진 범위 안에서 랜덤하게 스폰시키는 역할

using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [Header("Ball Prefab")]
    [SerializeField] private Ball _ballPrefab;

    [Space(20), Header("Spawn Setting")]
    [SerializeField] private PlayAreaModifier _playArea;
    [SerializeField] private BallMoveSpeedProvider _speedProvider;

    private Vector2 _leftPoint;
    private Vector2 _rightPoint;

    private void Start()
    {
        Rect area = _playArea.Area;
        _leftPoint = new Vector2(area.xMin, area.yMax);
        _rightPoint = new Vector2(area.xMax, area.yMax);
    }

    public void SpawnBall()
    {
        Ball ball = Instantiate(_ballPrefab, GetRandomSpawnPosition(), Quaternion.identity, null);

        if (ball != null)
        {
            ball.BallSetup(_speedProvider.GetBallMoveSpeed());
            ball.ActivateBall();
        }
    }

    private Vector2 GetRandomSpawnPosition()
    {
        return Vector2.Lerp(_leftPoint, _rightPoint, Random.value);
    }

    [ContextMenu("Spawn Ball")]
    private void Debug_SpawnBall()
    {
        SpawnBall();
    }
}
