// 작성일: 26.12.26
// 책임: 보드 게임이 시작되면 둘러보기 조작을 알려 주고, 플레이어가 해 보면 사라지는 안내 글씨 스크립트

using TMPro;
using UnityEngine;

public class LookAroundHint : MonoBehaviour
{
    [SerializeField] private ViewManager _viewManager;
    [SerializeField] private TMP_Text _text;
    [Tooltip("이 시간 이상 이어서 둘러보면 사라진다")]
    [SerializeField] private float _requiredLookTime = 1f;

    private float _lookTime;

    private void Awake()
    {
        _text.enabled = false;
    }

    private void Update()
    {
        // 보드 게임 중에만 시점을 바꿀 수 있다
        _text.enabled = _viewManager.CanPlayerChangeView;
        if (_viewManager.CanPlayerChangeView == false)
        {
            return;
        }

        _lookTime = _viewManager.IsPlayerView ? _lookTime + Time.deltaTime : 0f;
        if (_lookTime >= _requiredLookTime)
        {
            gameObject.SetActive(false);
        }
    }
}
