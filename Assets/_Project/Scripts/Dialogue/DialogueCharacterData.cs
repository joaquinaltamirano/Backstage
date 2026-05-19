using UnityEngine;

[CreateAssetMenu(fileName = "DialogueCharacter", menuName = "Backstage/Dialogue Character")]
public class DialogueCharacterData : ScriptableObject
{
    public ChatType CharacterType;

    public string CharacterName;

    public Sprite Avatar;

    public bool IsEventual;

    public int MinRunsBetweenMessages;
}