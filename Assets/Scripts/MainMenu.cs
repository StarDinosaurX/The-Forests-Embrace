using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync("Game");
    }
    public void Settings()
    {
        SceneManager.LoadSceneAsync("Credits");
    }
    public void Exit()
    {
        Application.Quit();
    }
}
