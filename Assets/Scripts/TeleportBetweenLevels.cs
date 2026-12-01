using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportBetweenLevels : MonoBehaviour, IInteractable
{
    public GameObject Player;
    public string cutscene;

    [SerializeField]
    private int teleportToX;
    [SerializeField]
    private int teleportToY;

    // Audio
    public AudioSource audioSource;
    public AudioClip soundFX;
    public int nextLevelNum;

    public bool canInteract()
    {
        return true;
    }

    // Teleport player to set coordinates
    public void Interact()
    {
        LevelManager.Instance.currentLevel = nextLevelNum;

        audioSource?.PlayOneShot(soundFX);
        Player.transform.position = new Vector2(teleportToX, teleportToY);

        SceneManager.LoadScene(cutscene);
    }
}
