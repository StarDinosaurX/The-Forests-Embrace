using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    // Variables
    public GameObject MainMenu;
    public GameObject Creds;

    // Methods
    private void Start()
    {
        MainMenu.SetActive(true);
        Creds.SetActive(false);
    }
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync("IntroCutscene");
    }
    public void Credits()
    {
        Creds.SetActive(true);
        MainMenu.SetActive(false);
    }
    public void Back()
    {
        MainMenu.SetActive(true);
        Creds.SetActive(false);
    }
    public void Exit()
    {
        Application.Quit();
    }
}
