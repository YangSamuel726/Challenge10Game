// 작성일: 26.12.21
// 책임: 씬 매핑을 관리하고 외부에 씬 로드 api 제공하는 클래스

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private static SceneLoader _instance;
    public static SceneLoader Instance => _instance;

    private bool _isBusy = false;
    public bool IsBusy => _isBusy;

    [SerializeField] private SceneTransition _transition;

    [Space(20), Header("Scene Mapping")]
    [SerializeField] private SceneMap[] _sceneMaps;
    private Dictionary<SceneID, SceneMap> _sceneMappingDict = new Dictionary<SceneID, SceneMap>();
    private HashSet<SceneID> _activateScene = new HashSet<SceneID>();

    [Space(20), Header("Scene Event")]
    [SerializeField] private FloatEventSO _sceneLoadStartEvent;
    [SerializeField] private EventSO _sceneLoadEndEvent;

    [Space(20), Header("Plus Setting")]
    [SerializeField] private float _middleWaitTime = 1f;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Mapping Init
        _sceneMappingDict.Clear();
        for (int i = 0; i < _sceneMaps.Length; i++)
        {
            SceneMap map = _sceneMaps[i];
            _sceneMappingDict.Add(map.SceneID, map);
        }
    }

    public async Task LoadSceneAsync(SceneID loadScene)
    {
        if (_isBusy)
        {
            Debug.LogWarning($"[{GetType()}]: LoadSceneAsync - Loader is already on task");
            return;
        }
        if (_activateScene.Contains(loadScene) == true)
        {
            Debug.LogWarning($"[{GetType()}]: LoadSceneAsync - Already loaded scene.");
            return;
        }
        if (_sceneMappingDict.TryGetValue(loadScene, out SceneMap map) == false)
        {
            Debug.LogError($"[{GetType()}]: LoadSceneAsync - SceneID is not in mapping.");
            return;
        }

        _isBusy = true;
        try
        {
            _sceneLoadStartEvent.Invoke(_transition.TransitionTime);
            await _transition.FadeOut();

            bool isSceneExclusive = map.Exclusive;
            if (isSceneExclusive == true)
            {
                await UnloadAnotherNotExclusiveScene();
            }

            await Awaitable.WaitForSecondsAsync(_middleWaitTime);

            await LoadScene(loadScene);

            await _transition.FadeIn();
            _sceneLoadEndEvent.Invoke();
        }
        finally
        {
            _isBusy = false;
        }
    }

    private async Task UnloadAnotherNotExclusiveScene()
    {
        List<Task> unloadTasks = new List<Task>(_activateScene.Count);
        List<SceneID> sceneIDs = new List<SceneID>(_activateScene);
        foreach (var id in sceneIDs)
        {
            if (_sceneMappingDict.TryGetValue(id, out SceneMap map) == false)
            {
                Debug.LogError($"[{GetType()}]: UnloadAnotherNotExclusiveScene - SceneID is not in mapping.");
                continue;
            }
            if (map.Exclusive == true)
            {
                Task unloadTask = UnloadScene(id);
                unloadTasks.Add(unloadTask);
            }
        }
        await Task.WhenAll(unloadTasks);
    }

    private async Task UnloadScene(SceneID sceneID)
    {
        if (_sceneMappingDict.TryGetValue(sceneID, out SceneMap map) == false)
        {
            Debug.LogError($"[{GetType()}]: UnloadScene - SceneID is not in mapping.");
            return;
        }

        bool isActivate = SceneManager.GetSceneByName(map.SceneName).IsValid();
        if (isActivate == true)
        {
            await SceneManager.UnloadSceneAsync(map.SceneName);
        }
        _activateScene.Remove(sceneID);
    }

    private async Task LoadScene(SceneID sceneID)
    {
        if (_sceneMappingDict.TryGetValue(sceneID, out SceneMap map) == false)
        {
            Debug.LogError($"[{GetType()}]: LoadScene - SceneID is not in mapping.");
            return;
        }

        await SceneManager.LoadSceneAsync(map.SceneName, LoadSceneMode.Additive);
        Scene addedScene = SceneManager.GetSceneByName(map.SceneName);
        SceneManager.SetActiveScene(addedScene);
        _activateScene.Add(sceneID);
    }
}

public enum SceneID
{
    None,
    // BootStrapper, // 항상 있어야 하는 씬 외부에서 접근 못하게 해야 함
    Title,
    InGame
}

[Serializable]
public struct SceneMap
{
    public string SceneName;
    public SceneID SceneID;
    public bool Exclusive;
}