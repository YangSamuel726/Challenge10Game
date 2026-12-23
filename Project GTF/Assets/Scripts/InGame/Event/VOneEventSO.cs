using UnityEngine;
using UnityEngine.Events;


public abstract class VOneEventSO<T> : ScriptableObject
{
    [SerializeField] private string _logDescription;
    private UnityEvent<T> unityEvent = new UnityEvent<T>();

    protected void OnEnable()
    {
        unityEvent?.RemoveAllListeners();
    }
    protected void OnDisable()
    {
        unityEvent?.RemoveAllListeners();
    }

    public void RegisterEvent(UnityAction<T> action)
    {
        unityEvent.AddListener(action);
    }
    public void UnregisterEvent(UnityAction<T> action)
    {
        unityEvent.RemoveListener(action);
    }

    public void Invoke(T value)
    {
        Debug.Log($"[Event]: Void - {_logDescription} - Invoked");
        unityEvent?.Invoke(value);
    }
}