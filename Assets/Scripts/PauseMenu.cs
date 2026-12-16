using Unity.ProjectAuditor.Editor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    // UI reference
    public GameObject pauseMenu;

    // Audio
    public AudioSource audioSource;
    public AudioClip clickSFX;

    private void Start()
    {
        // Somehow allows menu button to play sound effect on click before scene transition
        audioSource.clip = clickSFX;
    }

    // Resume the game
    public void Resume()
    {
        audioSource.PlayOneShot(clickSFX);
        PauseController.SetPause(false);
        pauseMenu.SetActive(false);

    }

    // Go back to main menu
    public void MainMenu()
    {
        audioSource.PlayOneShot(clickSFX);
        SceneManager.LoadSceneAsync("MainMenu");
    }
}
