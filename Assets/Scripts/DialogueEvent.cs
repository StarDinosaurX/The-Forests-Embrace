using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogueEvent", menuName = "DialogueEvent")]

public class DialogueEvent : ScriptableObject
{
    public string speakerName;
    public string[] dialogue;
    public bool[] autoProgressLines;
    public float autoProgressDelay;
    public float typingSpeed = 0.05f;
    public AudioClip textSound;
}
