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
