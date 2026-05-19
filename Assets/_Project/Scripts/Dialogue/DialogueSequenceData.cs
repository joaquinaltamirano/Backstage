using System.Collections.Generic;

[System.Serializable]
public class DialogueSequenceData
{
    public string SequenceId;

    public ChatType Character;

    public DialogueTriggerType TriggerType;

    public int Weight;

    public bool OneTimeOnly;

    public string RequiredFlag;

    public string BlockedFlag;

    public List<DialogueMessageData> Messages;

    public List<DialogueChoiceData> Choices;
}