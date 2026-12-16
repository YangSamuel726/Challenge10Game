using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour, IDifficultProvider
{
    [SerializeField] private string _nextScene;

    [SerializeField] private Button _startButton;
    [SerializeField] private Button _optionButton;
    [SerializeField] private Button _howToPlayButton;
    [SerializeField] private Button _exitButton;

    [SerializeField] private UnityEvent _onClickOptionButton;
    [SerializeField] private GameObject _howToPlayPanel;


    public void Start()
    {
        _startButton.onClick.AddListener(OnStart);
        _optionButton.onClick.AddListener(OnOption);
        _howToPlayButton.onClick.AddListener(OnHowToPlay);
        _exitButton.onClick.AddListener(OnExit);
    }

    private void OnStart()
    {
        SceneManager.LoadScene(_nextScene);
    }

    private void OnOption()
    {
        _onClickOptionButton?.Invoke();
    }

    public void OnHowToPlay()
    {
        _howToPlayPanel.SetActive(!_howToPlayPanel.activeSelf);
    }

    private void OnExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OnDestroy()
    {
        if (_startButton != null)
        {
            _startButton.onClick.RemoveListener(OnStart);
        }
    }

    public float GetCurrentDifficult()
    {
        return 0;
    }
}
