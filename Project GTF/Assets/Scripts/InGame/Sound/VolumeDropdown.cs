// 작성일: 26.12.26
// 책임: 인게임에서 오디오 버튼을 누르면 아래로 펼쳐지는 소리 조절 슬라이더 스크립트

using UnityEngine;
using UnityEngine.UI;

public class VolumeDropdown : MonoBehaviour
{
    [SerializeField] private Button _audioButton;
    [Tooltip("펼쳐질 부분. 위에서 아래로 펼쳐지도록 피벗 Y는 1")]
    [SerializeField] private RectTransform _dropdown;
    [SerializeField] private Slider _volumeSlider;
    [SerializeField] private float _openTime = 0.15f;

    private bool _isOpen;

    private void Awake()
    {
        _volumeSlider.value = AudioListener.volume;
        _volumeSlider.onValueChanged.AddListener(SetMasterVolume);
        _audioButton.onClick.AddListener(Toggle);
        _dropdown.localScale = new Vector3(1f, 0f, 1f);
    }

    private void Update()
    {
        float height = Mathf.MoveTowards(_dropdown.localScale.y, _isOpen ? 1f : 0f, Time.deltaTime / _openTime);
        _dropdown.localScale = new Vector3(1f, height, 1f);
    }

    private void Toggle()
    {
        _isOpen = _isOpen == false;
    }

    private void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
    }
}
