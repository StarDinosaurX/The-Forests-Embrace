using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class EndingDialogue : EntityDialogue
{
    // Next Cutscene Name (to load after dialogue ends)
    public string cutscene;

    public override void EndDialogue()
    {
        base.EndDialogue();

        // Load Ending Cutscene
        SceneManager.LoadScene(cutscene);
    }
}
