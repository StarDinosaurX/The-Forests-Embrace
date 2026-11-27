using UnityEngine;

public class PauseController : MonoBehaviour
{
    // Flag whether game is paused or not
    public static bool isGamePaused { get; private set; } = false;

    // Set game to be paused or unpaused as needed
    public static void SetPause(bool pause)
    {
        isGamePaused = pause;
    }
}
