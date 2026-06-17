using System.Collections.Generic;
using UnityEngine;

public enum ConversationTriggerType
{
    Normal,
    AmbitionLevelUp,
    BadgeUnlocked,
    Story,
    Ending,
    GuestEvent
}

[CreateAssetMenu(
    menuName =
    "Backstage/Conversation"
)]
public class
ConversationDefinition
    : ScriptableObject
{
    [Header("Identity")]
    public string
        ConversationId;

    public string
        ChatId;

    [Header("Unlock")]
    public int
        UnlockLevel;

    [Header("Behavior")]
    public bool
        IsIntro;

    public bool
        IsRepeatable;

    [Header("Blocks")]
    public List<
        ConversationBlock
    > Blocks =
        new();

    [Header("Trigger")]
    public ConversationTriggerType TriggerType =
    ConversationTriggerType.Normal;

    [Header("Frequency")]
    [Range(1, 100)]
    public int AppearanceWeight = 100;
}