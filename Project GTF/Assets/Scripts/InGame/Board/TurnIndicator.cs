// 작성일: 26.12.22
// 책임: 지금 누구 턴인지 불빛으로 보여주는 스크립트

using System.Collections;
using UnityEngine;

public class TurnIndicator : MonoBehaviour
{
    [SerializeField] private GameObject _playerLight;
    [SerializeField] private GameObject _opponentLight;

    [Space(20)]
    [SerializeField] private float _glitchTime = 1.4f;
    [SerializeField] private int _glitchCount = 4;

    [Space(20)]
    [SerializeField] private AudioSource _beepPlayer;
    [SerializeField] private AudioClip _opponentTurnSFX;
    [SerializeField] private AudioClip _playerTurnSFX;

    private ETurn _currentTurn;
    private Coroutine _glitchRoutine;

    private void Start()
    {
        Show(ETurn.None);
    }

    public void Show(ETurn turn)
    {
        _currentTurn = turn;

        TurnLightActivate(_currentTurn);
    }

    private void TurnLightActivate(ETurn turn)
    {
        _playerLight.SetActive(turn == ETurn.PlayerTurn);
        _opponentLight.SetActive(turn == ETurn.OpponentTurn);

        if (turn == ETurn.PlayerTurn)
        {
            _beepPlayer.PlayOneShot(_playerTurnSFX);
        }
        else if (turn == ETurn.OpponentTurn)
        {
            _beepPlayer.PlayOneShot(_opponentTurnSFX);
        }
    }

    // 고장 난 것처럼 두 불빛을 번갈아 깜빡인다
    public void Glitch()
    {
        if (_glitchCount <= 0)
        {
            Debug.LogWarning($"[{GetType()}]: Invalid GlitchCount");
            return;
        }

        if (_glitchRoutine != null)
        {
            StopCoroutine(_glitchRoutine);
        }
        _glitchRoutine = StartCoroutine(GlitchRoutine(_glitchTime, _glitchCount));
    }

    private IEnumerator GlitchRoutine(float time, int count)
    {
        // 반대 색, 원래 색, ..., 반대 색 간격을 랜덤으로 뽑고 합이 time이 되도록 나눈다
        float[] intervals = new float[count * 2 - 1];
        float total = 0f;
        for (int i = 0; i < intervals.Length; i++)
        {
            intervals[i] = Random.Range(0.2f, 1f);
            total += intervals[i];
        }

        float switchTime = Time.time;
        for (int i = 0; i < intervals.Length; i++)
        {
            ETurn otherTurn = _currentTurn == ETurn.PlayerTurn ? ETurn.OpponentTurn : ETurn.PlayerTurn;
            TurnLightActivate(i % 2 == 0 ? otherTurn : _currentTurn);

            switchTime += intervals[i] / total * time;
            while (Time.time < switchTime)
            {
                yield return null;
            }
        }

        // 도중에 턴이 바뀌었어도 현재 턴의 색으로 돌아온다
        TurnLightActivate(_currentTurn);
    }
}
