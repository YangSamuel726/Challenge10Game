// 작성일: 26.12.08
// 책임: 게임 난이도를 받아서 공의 스피드를 결정하는 스크립트
using UnityEngine;

public class BallMoveSpeedProvider : MonoBehaviour
{
    [Header("Difficult Provider")]
    [SerializeField] private GameObject _hasDifficultProvider;
    private IDifficultProvider _difficultProvider;

    [Space(20), Header("Ball Move Speed Setting")]
    [SerializeField] private float _minBallSpeed = 10;
    [SerializeField] private float _maxBallSpeed = 50;
    [SerializeField] private float _ballSpeedOffset = 8; // 공 속도에 추가로 랜덤하게 더해질 값

    private void Start()
    {
        IDifficultProvider difficultProvider = _hasDifficultProvider.GetComponentInChildren<IDifficultProvider>();
        if (difficultProvider != null)
        {
            _difficultProvider = difficultProvider;
        }
        else
        {
            Debug.LogError($"[{GetType()}]: DifficultProvider is null");
        }
    }

    public float GetBallMoveSpeed()
    {
        float difficult = _difficultProvider?.GetCurrentDifficult() ?? 0;
        float baseBallSpeed = Mathf.Lerp(_minBallSpeed, _maxBallSpeed, difficult);
        float offsetBallSpeed = Mathf.Lerp(0, _ballSpeedOffset, Random.value);
        return baseBallSpeed + offsetBallSpeed;
    }

    private void OnValidate()
    {
        IDifficultProvider difficultProvider = _hasDifficultProvider.GetComponentInChildren<IDifficultProvider>();
        if (difficultProvider == null)
        {
            _hasDifficultProvider = null;
        }
    }
}