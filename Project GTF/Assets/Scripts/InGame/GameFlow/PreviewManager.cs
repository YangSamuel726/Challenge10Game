// 작성일: 26.12.25
// 책임: 프리뷰 타임라인을 관리하는 스크립트

using UnityEngine;
using UnityEngine.Playables;

public class PreviewManager : MonoBehaviour
{
    [SerializeField] private PlayableDirector _timeline;
    [SerializeField] private EventSO _previewEndEvent;

    private void OnEnable()
    {
        _timeline.stopped += PreviewEnd;
    }
    private void OnDisable()
    {
        _timeline.stopped -= PreviewEnd;
    }

    public void PreviewStart()
    {
        _timeline.Play();
    }

    public void PreviewEnd(PlayableDirector director)
    {
        _previewEndEvent.Invoke();
    }
}
