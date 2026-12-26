// 작성일: 26.12.26
// 책임: 책상 조명을 잠시 깜빡이게 하는 스크립트

using System.Collections;
using UnityEngine;

public class LampFlicker : MonoBehaviour
{
    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
    // 긴 녹음에서 지직거림이 크고 몰려 있는 부분
    private const float SoundStartTime = 3.75f;

    [SerializeField] private Light _light;
    [Tooltip("조명과 함께 꺼질 전구")]
    [SerializeField] private Renderer _bulb;
    [SerializeField] private AudioSource _flickerPlayer;

    [Space(20)]
    [SerializeField] private int _flickerCount = 6;
    [SerializeField] private float _minInterval = 0.04f;
    [SerializeField] private float _maxInterval = 0.25f;

    private Color _bulbColor;

    private void Awake()
    {
        _bulbColor = _bulb.material.GetColor(EmissionColor);
    }

    public void Flicker()
    {
        StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        _flickerPlayer.Play();
        _flickerPlayer.time = SoundStartTime;

        for (int i = 0; i < _flickerCount; i++)
        {
            SetLight(false);
            yield return new WaitForSeconds(Random.Range(_minInterval, _maxInterval));
            SetLight(true);
            yield return new WaitForSeconds(Random.Range(_minInterval, _maxInterval));
        }

        _flickerPlayer.Stop();
    }

    private void SetLight(bool isOn)
    {
        _light.enabled = isOn;
        _bulb.material.SetColor(EmissionColor, isOn ? _bulbColor : Color.black);
    }
}
