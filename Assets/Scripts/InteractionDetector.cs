using System;
using UnityEngine;

public class InteractionDetector : MonoBehaviour
{
    // Closest Interactable
    private IInteractable interactableInRange = null;
    // Icon over player
    public GameObject interactionIcon;
    // Interaction Keybind
    private KeyCode interactKey = KeyCode.E;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactionIcon.SetActive(false);
    }

    // Interact with stored interactable
    void Update()
    {
        // Check if interact keybind pressed, if an interactable is stored, and if the interactable can still be interacted with
        if (Input.GetKeyDown(interactKey) && interactableInRange != null && interactableInRange.canInteract())
        {
            // If stored interactable exists (not null), then interact
            interactableInRange?.Interact();
            interactionIcon.SetActive(false);
        }
    }

    // If something enters circle collider trigger
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if Automatic Dialogue
        if (collision.TryGetComponent(out EntityDialogue dialogueEvent) && dialogueEvent.canInteract())
        {
            // Store the interactable (for skipping dialogue if needed)
            interactableInRange = dialogueEvent;
            // Interact with dialogue
            dialogueEvent.Interact();
        }
        // Check if the collision involves an interactable object that can interact
        else if (collision.TryGetComponent(out IInteractable interactable) && interactable.canInteract())
        {
            // Store the interactable
            interactableInRange = interactable;
            interactionIcon.SetActive(true);
        }
    }

    // If something leaves circle collider trigger
    private void OnTriggerExit2D(Collider2D collision)
    {
        // Check if the exiting object is the interactable stored
        if (collision.TryGetComponent(out IInteractable interactable) && interactable == interactableInRange)
        {
            // Clear stored interactable (now out of range)
            interactableInRange = null;
            interactionIcon.SetActive(false);
        }
    }
}
