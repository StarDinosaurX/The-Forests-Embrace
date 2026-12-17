using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    // General References
    public player1 player;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private LevelManager levelManager;
    private int currLevel;
    // Footstep sounds for each level
    public AudioClip[] level1footsteps;
    public AudioClip[] level2footsteps;

    void Start()
    {
        currLevel = levelManager.currentLevel;
    }

    void Update()
    {
        // Play footstep sounds based on player movement and current level
        if (player.isMoving)
        {
            // Check if the audio source is not playing and there are footstep sounds set for the current level
            if (!audioSource.isPlaying)
            {
                if (currLevel == 1 && level1footsteps.Length > 0)
                {
                    // Randomly select a footstep sound from the array for the current level
                    audioSource.clip = level1footsteps[Random.Range(0, level1footsteps.Length)];
                    audioSource.Play();
                }
                else if (currLevel == 2 && level2footsteps.Length > 0)
                {
                    // Randomly select a footstep sound from the array for the current level
                    audioSource.clip = level2footsteps[Random.Range(0, level2footsteps.Length)];
                    audioSource.Play();
                }
            }
        }
        else
        {
            // Stop the footstep sound if the player is not moving
            audioSource.Stop();
        }
    }
}
