using UnityEngine;
using UnityEngine.SceneManagement;

public class BootStrapperManager : MonoBehaviour
{
    [SerializeField] private string _nextScene;

    public void Start()
    {
        SceneManager.LoadScene(_nextScene);
    }
}
