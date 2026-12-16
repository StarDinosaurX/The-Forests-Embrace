using Unity.ProjectAuditor.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    // UI reference
    public GameObject pauseMenu;

    // Pause Button reference
    private KeyCode pauseButton = Keybinds.pauseKey;

    // Audio
    public AudioSource audioSource;
    public AudioClip clickSFX;

    private void Start()
    {
        // Somehow allows menu button to play sound effect on click before scene transition
        audioSource.clip = clickSFX;

        // Set pause button to keybind
        pauseButton = Keybinds.pauseKey;
    }

    private void Update()
    {
        // Check if pause button is pressed
        if (Input.GetKeyDown(pauseButton))
        {
            // If game is paused, resume game
            if (PauseController.isGamePaused)
            {
                Resume();
            }
            // If game is not paused, pause game
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        // Play click SFX
        audioSource.PlayOneShot(clickSFX);

        // Pause game (movements, etc.)
        PauseController.SetPause(true);
        // Show pause menu
        pauseMenu.SetActive(true);
    }

    // Resume the game
    public void Resume()
    {
        // Play click SFX
        audioSource.PlayOneShot(clickSFX);

        // Unpause game
        PauseController.SetPause(false);
        // Hide pause menu
        pauseMenu.SetActive(false);

    }

    // Go back to main menu
    public void MainMenu()
    {
        // Play click SFX
        audioSource.PlayOneShot(clickSFX);

        // Unpause game
        PauseController.SetPause(false);

        // Load Main Menu scene
        SceneManager.LoadSceneAsync("MainMenu");
    }
}
