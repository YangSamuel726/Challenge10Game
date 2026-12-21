// 작성일: 26.12.21
// 책임: void매개변수 이벤트 채널

using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "NewVoidEvent", menuName = "ScriptableObject/VoidEventChannel", order = 0)]
public class EventSO : ScriptableObject
{
    [SerializeField] private string _logDescription;
    private UnityEvent unityEvent = new UnityEvent();

    private void OnEnable()
    {
        unityEvent?.RemoveAllListeners();
    }
    private void OnDisable()
    {
        unityEvent?.RemoveAllListeners();
    }

    public void RegisterEvent(UnityAction action)
    {
        unityEvent.AddListener(action);
    }
    public void UnregisterEvent(UnityAction action)
    {
        unityEvent.RemoveListener(action);
    }

    public void Invoke()
    {
        Debug.Log($"[Event]: Void - {_logDescription} - Invoked");
        unityEvent?.Invoke();
    }
}
