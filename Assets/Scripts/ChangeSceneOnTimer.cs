using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeSceneOnTimer : MonoBehaviour
{
    // Field Variables
    public float changeTime;
    public string sceneName;
    private void Update()
    {
        // Decrease the timer and change the scene when it reaches 0
        changeTime -= Time.deltaTime;
        if(changeTime < 0 )
        {
            // Check if the scene to load is the main menu
            if (sceneName == "MainMenu")
            {
                // Reset level number to 1
                LevelManager.Instance.currentLevel = 1;
            }
            // Load the specified scene
            SceneManager.LoadScene(sceneName);
        }
    }
}
