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
    public TMP_Text SubtitleText;

    public Image i1;

    private Image avatarImage;

    private void Awake()
    {
        avatarImage =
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

        SubtitleText.text =
            data.HasUnreadMessages
            ? "Mensaje nuevo..."
            : "Hola, soy J...";

        avatarImage.sprite =
            avatarSprite;

        if (
            data.HasUnreadMessages
        )
        {
            i1.gameObject
                .SetActive(true);

            i1.sprite =
                ChatController
                .Instance
                .RedDotIcon;
        }
        else
        {
            i1.gameObject
                .SetActive(false);
        }
    }

    public void OnClick()
    {
        ChatController.Instance
            .OpenChat(chatData);
    }
}