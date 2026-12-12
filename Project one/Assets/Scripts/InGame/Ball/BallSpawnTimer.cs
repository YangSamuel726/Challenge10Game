// 작성일: 26.12.08
// 책임: 게임 난이도에 맞춰 스폰 타이머를 조절하며 이벤트를 발생시키는 역할

using UnityEngine;
using UnityEngine.Events;

public class BallSpawnTimer : MonoBehaviour
{
    [SerializeField] private GameObject _hasDifficultProvider;
    private IDifficultProvider _difficultProvider;

    [SerializeField] private float _minInterval = 0.3f;
    [SerializeField] private float _maxInterval = 1f;

    private bool _isRunning = true;

    [SerializeField] private UnityEvent _onSpawnTimeOver;

    private float _lastSpawnTime = 0;

    public float CurrentInterval => GetSpawnInterval();

    private void Start()
    {
        _lastSpawnTime = Time.time;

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

    private void Update()
    {
        if (_isRunning == false) { return; }

        if (Time.time - _lastSpawnTime > GetSpawnInterval())
        {
            _lastSpawnTime = Time.time;

            _onSpawnTimeOver.Invoke();
        }
    }

    private float GetSpawnInterval()
    {
        float difficult = _difficultProvider?.GetCurrentDifficult() ?? 0;
        float spawnInterval = Mathf.Lerp(_maxInterval, _minInterval, difficult);
        return spawnInterval;
    }

    public void StopTimer()
    {
        _isRunning = false;
    }
    public void BeginTimer()
    {
        _isRunning = true;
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
