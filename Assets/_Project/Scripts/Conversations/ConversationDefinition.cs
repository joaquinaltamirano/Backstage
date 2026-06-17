using System.Collections.Generic;
using UnityEngine;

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
}