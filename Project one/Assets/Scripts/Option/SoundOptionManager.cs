using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class SoundOptionManager : MonoBehaviour
{
    private static SoundOptionManager _instance;
    public static SoundOptionManager Instance => _instance;

    [SerializeField] private AudioMixer _audioMixer;

    public const float MinVolume = -80f;
    public const float MaxVolume = 0f;
    public const float InitVolume = -10f;
    private const string FloatBGMVolume = "BGMVolume";
    private float _currentBgmVolume = InitVolume;

    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
        }
    }

    private void Start()
    {
        DontDestroyOnLoad(this);

        if (PlayerPrefs.HasKey(FloatBGMVolume) == true)
        {
            SetBGMVolume(PlayerPrefs.GetFloat(FloatBGMVolume, InitVolume));
        }
        else
        {
            SetBGMVolume(InitVolume);
        }
    }

    public float GetBGMVolume()
    {
        return _currentBgmVolume;
    }

    public void SetBGMVolume(float volume)
    {
        _currentBgmVolume = Mathf.Clamp(volume, MinVolume, MaxVolume);
        _audioMixer.SetFloat(FloatBGMVolume, _currentBgmVolume);
    }

    public void SaveSoundOption()
    {
        PlayerPrefs.SetFloat(FloatBGMVolume, _currentBgmVolume);
        PlayerPrefs.Save();
    }
}
