// 작성일: 26.12.21
// 책임: 부트스트랩씬의 잡다한 일을 맡는 클래스

using System.Threading.Tasks;
using UnityEngine;

public class BootStrapperManager : MonoBehaviour
{
    [SerializeField] private SceneLoader _sceneLoader;
    [SerializeField] private SceneID _nextScene;

    private void Start()
    {
        Task task = _sceneLoader.LoadSceneAsync(_nextScene);
    }
}
