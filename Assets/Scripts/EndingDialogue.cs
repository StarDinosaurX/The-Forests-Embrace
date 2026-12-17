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

    private void Start()
    {
        // Hide close button (temp fix for bug where player can skip dialogue and cutscene)
        closeButton.SetActive(false);
    }

    public override void EndDialogue()
    {
        base.EndDialogue();

        // Load Ending Cutscene
        SceneManager.LoadScene(cutscene);
    }
}
