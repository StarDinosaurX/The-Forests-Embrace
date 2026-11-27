using UnityEngine;

[CreateAssetMenu(fileName ="NewSignInstruction", menuName ="Sign Instruction")]

public class SignInstruct : ScriptableObject
{
    public string[] instructions;
    public bool[] autoProgressLines;
    public float autoProgressDelay;
    public float typingSpeed = 0.05f;
    public AudioClip textSound;
}
