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

    [Header("Visual")]
    public CanvasGroup
        canvasGroup;

    private void Awake()
    {
        if (
            canvasGroup
            == null
        )
        {
            canvasGroup =
                GetComponent
                <CanvasGroup>();
        }
    }

    public void Initialize(
        ChatData data,
        Sprite avatarSprite
    )
    {
        chatData = data;

        // NAME
        NameText.text =
            data.DisplayName;

        // AVATAR
        if (
            Avatar != null
        )
        {
            Avatar.image.sprite =
                avatarSprite;
        }

        // LOCKED
        if (!data.IsUnlocked)
        {
            SubtitleText.text =
                "Bloqueado";

            i1.gameObject
                .SetActive(false);

            if (
                canvasGroup
                != null
            )
            {
                canvasGroup.alpha =
                    0.45f;
            }

            return;
        }

        // UNLOCKED
        if (
            canvasGroup
            != null
        )
        {
            canvasGroup.alpha =
                1f;
        }

        SubtitleText.text =
            data.HasUnreadMessages
            ? "Mensaje nuevo..."
            : "...";

        i1.gameObject
            .SetActive(
                data
                .HasUnreadMessages
            );

        if (
            data
            .HasUnreadMessages
        )
        {
            i1.sprite =
                ChatController
                .Instance
                .RedDotIcon;
        }
    }

    public void OnClick()
    {
        if (
            chatData
            == null
        )
            return;

        if (
            !chatData
            .IsUnlocked
        )
            return;

        ChatController
            .Instance
            .OpenChat(
                chatData
            );
    }
}