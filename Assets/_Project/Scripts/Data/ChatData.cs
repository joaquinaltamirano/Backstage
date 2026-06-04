using UnityEngine;

[System.Serializable]
public class ChatData
{
    public string ChatId;

    public string DisplayName;

    public ChatType ChatType;

    public bool IsPermanent;

    public bool HasUnreadMessages;

    public bool IsUnlocked;
}