// 작성일: 26.12.26
// 책임: 인게임 브금을 관리하는 스크립트

using UnityEngine;

public class BGMManager : MonoBehaviour
{
    [SerializeField] private AudioSource _bgmPlayer;
    [SerializeField] private float _initVolume = 1f;
    [SerializeField] private float _initAsyncTime = 1f;
    [SerializeField] private FloatEventSO _sceneLoadStartEvent;

    private void OnEnable()
    {
        _sceneLoadStartEvent.RegisterEvent(BGMFadeOut);

        _initVolume = Mathf.Clamp01(_initVolume);
    }
    private void Start()
    {
        _bgmPlayer.Play();
        VolumeControlAsync(_initAsyncTime, 0f, _initVolume);
    }
    private void OnDisable()
    {
        _sceneLoadStartEvent.UnregisterEvent(BGMFadeOut);
    }

    // 지금 볼륨에서 volume까지 time초 동안 바꾼다
    public void ChangeVolume(float volume, float time)
    {
        VolumeControlAsync(time, _bgmPlayer.volume, Mathf.Clamp01(volume));
    }

    private void BGMFadeOut(float fadeoutTime)
    {
        VolumeControlAsync(fadeoutTime, _bgmPlayer.volume, 0f);
    }

    private async void VolumeControlAsync(float controlTime, float fromVolume, float toVolume)
    {
        float elapsedTime = 0;
        while (elapsedTime < controlTime)
        {
            elapsedTime += Time.deltaTime;

            float t = elapsedTime / controlTime;
            t = Mathf.Clamp01(t);

            _bgmPlayer.volume = Mathf.Lerp(fromVolume, toVolume, t);

            await Awaitable.NextFrameAsync();
        }
        _bgmPlayer.volume = toVolume;
    }
}
