using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    [SerializeField] private string SceneName;

    public void ChangeToScene(string SceneName)
    {
        SceneManager.LoadScene(SceneName);
    }
}
