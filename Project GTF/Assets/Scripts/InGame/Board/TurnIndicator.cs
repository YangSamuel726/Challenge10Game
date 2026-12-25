// 작성일: 26.12.22
// 책임: 지금 누구 턴인지 불빛으로 보여주는 스크립트

using System.Collections;
using UnityEngine;

public class TurnIndicator : MonoBehaviour
{
    [SerializeField] private GameObject _playerLight;
    [SerializeField] private GameObject _opponentLight;

    [Space(20)]
    [SerializeField, Range(0f, 1f)] private float _glitchChance = 0.5f;
    [SerializeField] private float _farGlitchTime = 2f;
    [SerializeField] private float _nearGlitchTime = 1.4f;
    [SerializeField] private int _farGlitchCount = 2;
    [SerializeField] private int _nearGlitchCount = 4;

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

    // 확률로 고장 연출 실행. 상대가 골에 가까울수록(progress 0 ~ 1) 짧은 시간에 많이 깜빡인다
    public void TryGlitch(float progress)
    {
        if (Random.value >= _glitchChance)
        {
            return;
        }

        float time = Mathf.Lerp(_farGlitchTime, _nearGlitchTime, progress);
        int count = Mathf.RoundToInt(Mathf.Lerp(_farGlitchCount, _nearGlitchCount, progress));
        GlitchLight(time, count);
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

    private void GlitchLight(float time, int count)
    {
        if (count <= 0)
        {
            Debug.LogWarning($"[{GetType()}]: Invalid GlitchCount");
            return;
        }

        if (_glitchRoutine != null)
        {
            StopCoroutine(_glitchRoutine);
        }
        _glitchRoutine = StartCoroutine(GlitchRoutine(time, count));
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
