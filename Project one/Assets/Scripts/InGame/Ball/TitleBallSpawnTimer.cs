// 작성일: 26.12.15
// 책임: 타이틀 씬의 볼 스포너들을 받아서 일정 주기마다 번갈아가면서 공을 스폰하게 만드는 클래스

using UnityEngine;

public class TitleBallSpawnTimer : MonoBehaviour
{
    [SerializeField] private BallSpawner[] _spawners;
    [SerializeField] private float _spawnInterval = 0.1f;
    private float _elapsedTime;
    private int _fireSpawnerIndex = 0;

    private void Start()
    {
        _spawnInterval = Mathf.Max(0.01f, _spawnInterval);
    }

    private void Update()
    {
        if (_spawners.Length == 0) { return; }

        _elapsedTime += Time.deltaTime;
        if (_elapsedTime > _spawnInterval)
        {
            _elapsedTime = 0;

            _spawners[_fireSpawnerIndex].SpawnBall();

            _fireSpawnerIndex = (_fireSpawnerIndex + 1) % _spawners.Length;
        }
    }
}
