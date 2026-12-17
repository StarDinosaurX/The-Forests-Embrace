using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;

public class EntityDialogue : MonoBehaviour, IInteractable
{
    // Reference to the currect internal dialogue data
    public DialogueEvent dialogueData;
    // UI reference
    public GameObject dialoguePanel;
    // Dialogue Text
    public TMP_Text dialogueText;
    // Name Text
    public GameObject dialogueLabel;
    public TMP_Text nameText;

    // Indexed line of dialogue
    private int dialogueIndex;
    // Typing/Dialogue Status
    private bool isTyping, isDialogueActive = false;

    // Audio
    public AudioSource audioSource;
    public AudioClip typingSound;

    // Bool to keep track of whether a full interaction has happened yet or not
    private bool interactable = true;

    public bool canInteract()
    {
        return interactable;
    }

    public virtual void Interact()
    {
        // If no dialogue data or game is paused (and not already in dialogue), do nothing
        if (dialogueData == null || (PauseController.isGamePaused && !isDialogueActive))
        {
            return;
        }
        // Allows skipping dialogue if already active (using interaction keybind)
        if (isDialogueActive)
        {
            // Display Next Line all at once
            NextLine();
        }
        else
        {
            // Show name text
            dialogueLabel.SetActive(true);
            nameText.SetText(dialogueData.speakerName);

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

        // Check if currently typing, if so, finish typing the current line
        if (isTyping)
        {
            StopAllCoroutines();
            // Auto-complete full line into text box (instead of one-by-one letters)
            dialogueText.SetText(dialogueData.dialogue[dialogueIndex]);
            isTyping = false;
        }
        // Check if there is another line
        else if (++dialogueIndex < dialogueData.dialogue.Length)
        {
            // Type next line
            StartCoroutine(TypeLine());
        }
        // If no lines left to show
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
        foreach (char letter in dialogueData.dialogue[dialogueIndex])
        {
            dialogueText.text += letter;
            // Slow down for visual effect
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        // Mark line as complete
        isTyping = false;
        // Stop typing sound
        audioSource.Stop();

        // If auto-progressing, apply delay before allowing next line to start
        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            // Display Next Line
            NextLine();
        }
    }

    public virtual void EndDialogue()
    {
        // Stop Typing & Erase Text
        StopAllCoroutines();
        isDialogueActive = false;
        nameText.SetText("");
        dialogueLabel.SetActive(false);
        dialogueText.SetText("");
        dialoguePanel.SetActive(false);

        // Stop typing sound
        audioSource.Stop();

        // Don't allow interaction again
        interactable = false;
        
        // Allow player movement again
        PauseController.SetPause(false);
    }
}
