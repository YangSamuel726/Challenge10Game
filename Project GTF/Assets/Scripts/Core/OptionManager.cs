// 작성일: 26.12.26
// 책임: 옵션창을 열고 닫으며 전체 소리 크기를 조절하는 스크립트

using UnityEngine;
using UnityEngine.UI;

public class OptionManager : MonoBehaviour
{
    private static OptionManager _instance;
    public static OptionManager Instance => _instance;

    [SerializeField] private GameObject _panel;
    [SerializeField] private Slider _volumeSlider;
    [SerializeField] private Button _closeButton;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        _volumeSlider.onValueChanged.AddListener(SetMasterVolume);
        _closeButton.onClick.AddListener(Close);
        _panel.SetActive(false);
    }

    public void Open()
    {
        // 인게임에서 바꾼 소리 크기를 반영한다
        _volumeSlider.value = AudioListener.volume;
        _panel.SetActive(true);
    }

    public void Close()
    {
        _panel.SetActive(false);
    }

    private void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
    }
}
