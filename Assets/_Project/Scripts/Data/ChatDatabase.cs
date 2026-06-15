using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    menuName =
    "Backstage/Chat Database"
)]
public class ChatDatabase
    : ScriptableObject
{
    public List<ChatDefinition>
        Chats;
}