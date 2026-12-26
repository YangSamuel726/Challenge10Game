// 작성일: 26.12.21
// 책임: Title씬의 UI연결과 씬 관계를 담당하는 스크립트

using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private SceneID _nextScene;

    [Space(20), Header("UI Reference")]
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _optionButton;

    private void Start()
    {
        _startButton?.onClick.AddListener(OnStart);
        _optionButton?.onClick.AddListener(OnOption);
    }

    private void OnStart()
    {
        if (SceneLoader.Instance == null)
        {
            Debug.LogWarning($"[{GetType()}]: SceneLoader가 null입니다.");
            return;
        }

        Task task = SceneLoader.Instance.LoadSceneAsync(_nextScene);
    }

    private void OnOption()
    {
        if (OptionManager.Instance == null)
        {
            Debug.LogWarning($"[{GetType()}]: OptionManager가 null입니다.");
            return;
        }

        OptionManager.Instance.Open();
    }
}
