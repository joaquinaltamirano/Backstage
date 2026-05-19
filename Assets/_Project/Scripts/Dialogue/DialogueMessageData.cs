using UnityEngine;

[System.Serializable]
public class DialogueMessageData
{
    public bool IsPlayer;

    public string SpeakerId;

    [TextArea]
    public string Message;
}