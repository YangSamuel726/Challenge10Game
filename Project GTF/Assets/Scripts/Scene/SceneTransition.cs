// 작성일: 26.12.21
// 책임: 씬의 화면 전환 연출을 담당하는 클래스

using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] private GameObject _transitionObject;
    [SerializeField] private Image _transitionPanel;
    [SerializeField] private float _transitionTime = 1f;
    [SerializeField] private Color _fadeOutColor;
    [SerializeField] private Color _fadeInColor;

    public float TransitionTime => _transitionTime;

    private bool _isBusy = false;

    private void Start()
    {
        _transitionObject.SetActive(false);
        _isBusy = false;
    }

    public async Task FadeIn()
    {
        if (_isBusy == true)
        {
            Debug.LogWarning($"[{GetType()}]: Transition already excuted");
        }
        _isBusy = true;

        _transitionPanel.color = _fadeOutColor;
        _transitionObject.SetActive(true);
        float elapsedTime = 0f;
        while (elapsedTime < _transitionTime)
        {
            float t = Mathf.InverseLerp(0, _transitionTime, elapsedTime);
            t = Mathf.Clamp01(t);

            Color currentColor = Color.Lerp(_fadeOutColor, _fadeInColor, t);
            _transitionPanel.color = currentColor;

            elapsedTime += Time.deltaTime;
            await Awaitable.NextFrameAsync();
        }

        _transitionObject.SetActive(false);
        _isBusy = false;
    }
    public async Task FadeOut()
    {
        if (_isBusy == true)
        {
            Debug.LogWarning($"[{GetType()}]: Transition already excuted");
        }
        _isBusy = true;

        _transitionPanel.color = _fadeInColor;
        _transitionObject.SetActive(true);
        float elapsedTime = 0f;
        while (elapsedTime < _transitionTime)
        {
            float t = Mathf.InverseLerp(0, _transitionTime, elapsedTime);
            t = Mathf.Clamp01(t);

            Color currentColor = Color.Lerp(_fadeInColor, _fadeOutColor, t);
            _transitionPanel.color = currentColor;

            elapsedTime += Time.deltaTime;
            await Awaitable.NextFrameAsync();
        }
        _isBusy = false;
    }
}
