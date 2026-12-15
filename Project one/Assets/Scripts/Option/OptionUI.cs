// 작성일 26.12.15
// 책임: UI와 각 옵션 매니저를 이어주는 스크립트

using UnityEngine;
using UnityEngine.UI;

public class OptionUI : MonoBehaviour
{
    [SerializeField] private GameObject _optionObject;
    [SerializeField] private Button[] _exitOptionButtons;
    [SerializeField] private Slider _bgmVolumeSlider;

    private void Start()
    {
        // exitButtons 이벤트 등록
        for (int i = 0; i < _exitOptionButtons.Length; i++)
        {
            Button _exitButton = _exitOptionButtons[i];
            if (_exitButton != null)
            {
                _exitButton.onClick.AddListener(CloseOption);
            }
        }

        // Sound Slider 이벤트 등록 및 초기화
        _bgmVolumeSlider?.onValueChanged.AddListener(SetBGMVolume);
        _bgmVolumeSlider.minValue = SoundOptionManager.MinVolume;
        _bgmVolumeSlider.maxValue = SoundOptionManager.MaxVolume;
        _bgmVolumeSlider.SetValueWithoutNotify(SoundOptionManager.Instance.GetBGMVolume());
    }

    public void OpenOption()
    {
        _optionObject.SetActive(true);
    }

    public void CloseOption()
    {
        _optionObject.SetActive(false);

        // 사운드 설정 저장
        SoundOptionManager.Instance.SaveSoundOption();
    }

    private void SetBGMVolume(float volume)
    {
        SoundOptionManager.Instance.SetBGMVolume(volume);
    }
}
