using UnityEngine;

public class DialogueRuntimeController : MonoBehaviour
{
    public DialogueSequenceData CurrentSequence;

    public void StartDialogue(DialogueSequenceData sequence)
    {
        CurrentSequence = sequence;

        Debug.Log("Dialogue Started: " + sequence.SequenceId);
    }

    public void EndDialogue()
    {
        CurrentSequence = null;

        Debug.Log("Dialogue Ended");
    }
}