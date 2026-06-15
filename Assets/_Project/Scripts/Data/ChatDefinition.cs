using UnityEngine;

[CreateAssetMenu(
    menuName =
    "Backstage/Chat Definition"
)]
public class ChatDefinition
    : ScriptableObject
{
    public string ChatId;

    public string DisplayName;

    public ChatType ChatType;

    public bool StartsUnlocked;

    public bool IsPermanent;
}