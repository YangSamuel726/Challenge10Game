// 작성일: 26.12.08
// 책임: 시간 흐름에 따라 게임 난이도를 0~1 사이로 표현하는 클래스

using System;
using UnityEngine;

public interface IDifficultProvider
{
    /// <summary>
    /// 난이도를 0~1사이로 보내줌(1이 높은 난이도를 의미함)
    /// </summary>
    /// <returns></returns>
    public float GetCurrentDifficult();
}

public class GameDifficultController : MonoBehaviour, IDifficultProvider
{
    [Header("인게임설정")]
    [SerializeField] private float _arriveMaxDifficultTime = 120.0f;

    private float _gameStartTick = 0;

    public float ElapsedTime => Time.time - _gameStartTick;

    private void Start()
    {
        _gameStartTick = Time.time;
    }

    public float GetCurrentDifficult()
    {
        return Mathf.InverseLerp(0, _arriveMaxDifficultTime, Time.time - _gameStartTick);
    }
}
