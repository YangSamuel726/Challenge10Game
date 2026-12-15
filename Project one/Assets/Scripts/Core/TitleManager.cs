using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour, IDifficultProvider
{
    [SerializeField] private string _nextScene;

    [SerializeField] private Button _startButton;
    [SerializeField] private Button _optionButton;
    [SerializeField] private Button _exitButton;

    public void Start()
    {
        _startButton.onClick.AddListener(OnStart);
        _optionButton.onClick.AddListener(OnOption);
        _exitButton.onClick.AddListener(OnExit);
    }

    private void OnStart()
    {
        SceneManager.LoadScene(_nextScene);
    }

    private void OnOption()
    {
        Debug.Log($"[TitleManager]: Option 버튼 눌림");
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
