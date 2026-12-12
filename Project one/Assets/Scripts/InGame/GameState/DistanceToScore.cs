// 작성일: 26.12.11
// 책임: 거리를 받아서 점수로 치환하고 GameScore에 넘기는 클래스

using UnityEngine;

public class DistanceToScore : MonoBehaviour
{
    [SerializeField] private GameScore _gameScore;
    [SerializeField] private GameDifficultController _difficultProvider;
    [SerializeField] private AnimationCurve _scoreCurve;

    private const float BASESCORE = 1.0f;

    public void CalculatedDistanceToScore(float distance)
    {
        _gameScore.AddScore(CalculateScore(distance));
    }

    private float CalculateScore(float distance)
    {
        float multiple = _scoreCurve.Evaluate(distance);

        return BASESCORE * Mathf.Floor(multiple);
    }

}
