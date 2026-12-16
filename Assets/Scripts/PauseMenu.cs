using Unity.ProjectAuditor.Editor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    // UI reference
    public GameObject pauseMenu;
    
    // Resume the game
    public void Resume()
    {
        PauseController.SetPause(false);
        pauseMenu.SetActive(false);

    }

    // Go back to main menu
    public void MainMenu()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }
}
