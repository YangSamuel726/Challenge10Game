// 작성일: 26.12.26
// 책임: 상대 진행도에 따라 빗소리를 줄이고 바깥 발소리를 키우는 스크립트

using UnityEngine;

public class ApproachSound : MonoBehaviour
{
    [SerializeField] private BoardManager _boardManager;
    [SerializeField] private BGMManager _bgmManager;
    [SerializeField] private AudioSource _footstepPlayer;

    [Space(20), Header("가로: 상대 진행도(0 ~ 1), 세로: 볼륨(0 ~ 1)")]
    [SerializeField] private AnimationCurve _rainVolume = AnimationCurve.Linear(0f, 0.5f, 1f, 0.05f);
    [SerializeField] private AnimationCurve _footstepVolume = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    [Space(20)]
    [SerializeField] private float _rainChangeTime = 1f;
    [SerializeField] private float _footstepFadeTime = 0.3f;

    private bool _isWalking;

    private void Start()
    {
        _footstepPlayer.volume = 0f;
    }

    private void Update()
    {
        // 걷는 도중에 멈춰도 소리가 뚝 끊기지 않게 줄인 뒤 멈춘다
        float targetVolume = _isWalking ? _footstepVolume.Evaluate(_boardManager.OpponentProgress) : 0f;
        _footstepPlayer.volume = Mathf.MoveTowards(_footstepPlayer.volume, targetVolume, Time.deltaTime / _footstepFadeTime);

        if (_isWalking == false && _footstepPlayer.isPlaying && _footstepPlayer.volume <= 0f)
        {
            _footstepPlayer.Pause();
        }
    }

    // 상대 말이 움직이기 시작할 때
    public void StartWalk()
    {
        _isWalking = true;
        _footstepPlayer.Play();
    }

    // 상대 말이 멈췄을 때
    public void StopWalk()
    {
        _isWalking = false;
        _bgmManager.ChangeVolume(_rainVolume.Evaluate(_boardManager.OpponentProgress), _rainChangeTime);
    }
}
