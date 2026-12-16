using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuManager : MonoBehaviour
{
    public void ChangeScene(string sceneToLoad)
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(sceneToLoad);
    }

    public void ReloadScene()
    {   
        string sceneName = SceneManager.GetActiveScene().name;
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(sceneName);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
