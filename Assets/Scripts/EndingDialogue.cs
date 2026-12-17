using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class EndingDialogue : EntityDialogue
{
    // Next Cutscene Name (to load after dialogue ends)
    public string cutscene;
    // Close button (to hide)
    public GameObject closeButton;

    public override void Interact()
    {
        // Hide close button (temp fix for bug where player can skip dialogue and cutscene)
        closeButton.SetActive(false);

        // Call base interact method
        base.Interact();
    }

    public override void EndDialogue()
    {
        base.EndDialogue();

        // Load Ending Cutscene
        SceneManager.LoadScene(cutscene);

        // Reset close button for future use -- I dont even know if this is necessary but it seems like a good idea
        closeButton.SetActive(true);
    }
}
