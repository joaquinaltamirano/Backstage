using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatButtonController
    : MonoBehaviour
{
    private ChatData chatData;

    [Header("UI")]
    public Button Avatar;

    public TMP_Text NameText;

    public GameObject UnreadDot;

    private Image AvatarImage;

    private void Awake()
    {
        AvatarImage =
            Avatar.GetComponent<Image>();
    }

    public void Initialize(
        ChatData data,
        Sprite avatarSprite
    )
    {
        chatData = data;

        NameText.text =
            data.DisplayName;

        AvatarImage.sprite =
            avatarSprite;

        UnreadDot.SetActive(
            data.HasUnreadMessages
        );
    }

    public void OnClick()
    {
        ChatController.Instance
            .OpenChat(chatData);
    }
}