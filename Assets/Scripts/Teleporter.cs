using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class Teleporter : MonoBehaviour, IInteractable
{
    public GameObject Player;

    [SerializeField]
    private int teleportToX;
    [SerializeField]
    private int teleportToY;

    // Audio
    public AudioSource audioSource;
    public AudioClip soundFX;

    public bool canInteract()
    {
        return true;
    }

    // Teleport player to set coordinates
    public void Interact()
    {
        audioSource?.PlayOneShot(soundFX);
        Player.transform.position = new Vector2(teleportToX, teleportToY);
    }
}
