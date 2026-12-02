using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagement : MonoBehaviour
{
    [SerializeField] private string sceneName;

    public void OnClick()
    {
        SceneManager.LoadScene(sceneName);
    }
}