// 작성일: 26.12.26
// 책임: 마지막 연출 타임라인에서 연출관련 함수를 담당하는 스크립트

using UnityEngine;
using UnityEngine.Playables;

public class GameEndTimeline : MonoBehaviour
{
    [SerializeField] private PlayableDirector _playerWinTimeline;
    [SerializeField] private PlayableDirector _playerLoseTimeline;

    [SerializeField] private GameObject _gameEndPanel;

    [SerializeField] private EventSO _timelineEndEvent;

    private void OnEnable()
    {
        _playerWinTimeline.stopped += TimelineEndEvent;
        _playerLoseTimeline.stopped += TimelineEndEvent;
    }

    private void OnDisable()
    {
        _playerWinTimeline.stopped -= TimelineEndEvent;
        _playerLoseTimeline.stopped -= TimelineEndEvent;
    }

    public void PlayPlayerWinTimeline()
    {
        _playerWinTimeline.Play();
    }

    public void PlayPlayerLoseTimeline()
    {
        _playerLoseTimeline.Play();
    }

    public void TimelineEndEvent(PlayableDirector director)
    {
        _timelineEndEvent.Invoke();
    }

    public void ActivateGameEndPanel()
    {
        _gameEndPanel.SetActive(true);
    }
}
