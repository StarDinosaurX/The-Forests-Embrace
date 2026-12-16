using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    // Variables
    public GameObject MainMenu;
    public GameObject Creds;

    // Audio
    public AudioSource audioSource;
    public AudioClip clickSFX;

    // Methods
    private void Start()
    {
        MainMenu.SetActive(true);
        Creds.SetActive(false);
        // Somehow allows play button to play sound effect on click before scene transition
        audioSource.clip = clickSFX;
    }
    public void PlayGame()
    {
        audioSource.PlayOneShot(clickSFX);
        SceneManager.LoadSceneAsync("IntroCutscene");
    }
    public void Credits()
    {
        audioSource.PlayOneShot(clickSFX);
        Creds.SetActive(true);
        MainMenu.SetActive(false);
    }
    public void Back()
    {
        audioSource.PlayOneShot(clickSFX);
        MainMenu.SetActive(true);
        Creds.SetActive(false);
    }
    public void Exit()
    {
        audioSource.PlayOneShot(clickSFX);
        Application.Quit();
    }
}
