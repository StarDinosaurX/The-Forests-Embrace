using System.Collections;
using TMPro;
using UnityEngine;

public class Sign : MonoBehaviour, IInteractable
{
    // Reference to the currect sign data
    public SignInstruct instructionData;
    // UI reference
    public GameObject dialoguePanel;
    // Dialogue Text
    public TMP_Text dialogueText;

    // Indexed line of dialogue
    private int dialogueIndex;
    // Typing/Dialogue Status
    private bool isTyping, isDialogueActive = false;

    // Audio
    public AudioSource audioSource;
    public AudioClip typingSound;

    public bool canInteract() { return true; }

    public void Interact()
    {
        // If no dialogue data or game is paused (and not already in dialogue), do nothing
        if (instructionData == null || (PauseController.isGamePaused && !isDialogueActive))
        {
            return;
        }
        // Allows skipping dialogue if already active (using interaction keybind)
        if (isDialogueActive)
        {
            // Display Next Line all at once
            NextLine();
        }
        // Start dialogue if not already active
        else
        {
            // Start Dialogue
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        // Set dialogue on and start at first index
        isDialogueActive = true;
        dialogueIndex = 0;

        // Activate UI and prevent player from moving
        dialoguePanel.SetActive(true);
        PauseController.SetPause(true);

        // Type Line
        StartCoroutine(TypeLine());
    }

    void NextLine()
    {
        // Stop typing sound
        audioSource.Stop();

        if (isTyping)
        {
            StopAllCoroutines();
            // Auto-complete full line into text box (instead of one-by-one letters)
            dialogueText.SetText(instructionData.instructions[dialogueIndex]);
            isTyping = false;
        }
        // Check if there is another line
        else if (++dialogueIndex < instructionData.instructions.Length)
        {
            // Type next line
            StartCoroutine(TypeLine());
        }
        // No lines left to show
        else
        {
            // End Dialogue
            EndDialogue();
        }
    }

    IEnumerator TypeLine()
    {
        // Start with a blank dialogue box
        isTyping = true;
        dialogueText.SetText("");

        // Play typing sound
        audioSource.Play();

        // One-by-one add each letter to the text
        foreach (char letter in instructionData.instructions[dialogueIndex])
        {
            dialogueText.text += letter;
            // Slow down for visual effect
            yield return new WaitForSeconds(instructionData.typingSpeed);
        }

        // Mark line as complete
        isTyping=false;
        // Stop typing sound
        audioSource.Stop();

        // If auto-progressing, apply delay before allowing next line to start
        if (instructionData.autoProgressLines.Length > dialogueIndex && instructionData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(instructionData.autoProgressDelay);
            // Display Next Line
            NextLine();
        }
    }

    public void EndDialogue()
    {
        // Stop Typing & Erase Text
        StopAllCoroutines();
        isDialogueActive = false;
        isTyping = false;
        dialogueText.SetText("");
        dialoguePanel.SetActive(false);

        // Stop typing sound
        audioSource.Stop();

        // Allow player movement again
        PauseController.SetPause(false);
    }
}
