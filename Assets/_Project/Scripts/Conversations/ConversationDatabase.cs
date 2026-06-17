using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    menuName =
    "Backstage/Conversation Database"
)]
public class
ConversationDatabase
    : ScriptableObject
{
    public List<
        ConversationDefinition
    > Conversations =
        new();
}