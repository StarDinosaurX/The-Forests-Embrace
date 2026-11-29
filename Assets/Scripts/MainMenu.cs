using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync("Game");
    }
    public void Credits()
    {
        SceneManager.LoadSceneAsync("Credits");
    }
    public void Exit()
    {
        Application.Quit();
    }
}
