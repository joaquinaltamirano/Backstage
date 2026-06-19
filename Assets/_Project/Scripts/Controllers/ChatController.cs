using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatController : MonoBehaviour
{
    public static ChatController Instance;

    [Header("Data")]
    public List<ChatData> FixedChats = new();

    public ChatData CurrentChat;
    public ChatState CurrentState;

    private ChatData lastOpenedChat;

    [Header("Header")]
    public Button HeaderButton;
    public Button Avatar;

    public TMP_Text Title;
    public TMP_Text Subtitle;

    public GameObject i1;
    public Image i2;

    [Header("Avatars")]
    public Sprite LMPAvatar;
    public Sprite BackIcon;

    public Sprite BossAvatar;
    public Sprite MomAvatar;
    public Sprite JesseAvatar;
    public Sprite CaralocoAvatar;

    [Header("Icons")]
    public Sprite RedDotIcon;

    public Sprite PinIcon;
    public Sprite TrashIcon;
    public Sprite LMPIcon;
    public Sprite HomeIcon;
    public Sprite WarningIcon;
    public Sprite UnknownIcon;
    public Sprite MicrophoneIcon;
    public Sprite PercentIcon;
    public Sprite ShakaIcon;
    public Sprite SixtySevenIcon;

    [Header("Scroll")]
    public Transform Content;

    [Header("Prefabs")]
    public GameObject ChatButtonPrefab;
    public GameObject MessagePrefab;

    [Header("Conversation")]
    public ConversationRenderer ConversationRenderer;

    private Image avatarImage;

    private void Awake()
    {
        Instance = this;

        avatarImage =
            Avatar.GetComponent<Image>();
    }

    private void Start()
    {
        ChatService
            .Instance
            ?.Initialize();

        ConversationService
            .Instance
            ?.InitializeConversations();

        RefreshChats();
    }

    public void RefreshChats()
    {
        if (
            ChatService
            .Instance
            == null
        )
            return;

        FixedChats =
            ChatService
            .Instance
            .GetChats();

        OpenOutState();
    }

    public void OpenWorkChat()
    {
        ChatData workChat =
            ChatService
            .Instance
            .GetChat(
                "work"
            );

        if (
            workChat == null
        )
        {
            Debug.LogError(
                "Work chat not found."
            );

            return;
        }

        OpenChat(
            workChat
        );
    }

    public void OpenChat(
    ChatData chat
)
    {
        CurrentChat =
            chat;

        lastOpenedChat =
            chat;

        ChatService
            .Instance
            .MarkAsRead(
                chat.ChatId
            );

        SaveManager
    .Instance
    .CurrentSave
    .LastOpenedChatId =
        chat.ChatId;

        SaveManager
            .Instance
            .SaveGame();

        OpenInState();
    }

    public void CloseChat()
    {
        // Remove eventual only if it was opened
        if (
            lastOpenedChat != null
            && !lastOpenedChat.IsPermanent
        )
        {
            FixedChats.Remove(
                lastOpenedChat
            );
        }

        CurrentChat = null;
        lastOpenedChat = null;

        OpenOutState();
    }

    private void OpenOutState()
    {
        CurrentState =
            ChatState.OUT;

        ClearContent();

        SetupWorkHeader();

        List<ChatData>
    orderedChats =
        new(
            FixedChats
        );

        PlayerSaveData save =
    SaveManager
    .Instance
    .CurrentSave;

        orderedChats.Sort(
            (a, b) =>
            {
                // unread arriba
                if (
                    a.HasUnreadMessages
                    !=
                    b.HasUnreadMessages
                )
                {
                    return b
                        .HasUnreadMessages
                        .CompareTo(
                            a
                            .HasUnreadMessages
                        );
                }

                // ultimo abierto arriba
                bool aLast =
                    a.ChatId
                    ==
                    save
                    .LastOpenedChatId;

                bool bLast =
                    b.ChatId
                    ==
                    save
                    .LastOpenedChatId;

                if (aLast != bLast)
                {
                    return bLast
                        .CompareTo(
                            aLast
                        );
                }

                // unlocked arriba
                if (
                    a.IsUnlocked
                    !=
                    b.IsUnlocked
                )
                {
                    return b
                        .IsUnlocked
                        .CompareTo(
                            a
                            .IsUnlocked
                        );
                }

                return 0;
            }
        );

        foreach (
            ChatData chat
            in orderedChats
        )
        {
            bool shouldShow =
                chat.IsUnlocked
                ||
                chat.ChatId
                    .ToLower()
                == "boss";

            if (!shouldShow)
                continue;

            GameObject button =
                Instantiate(
                    ChatButtonPrefab,
                    Content
                );

            ChatButtonController
                controller =
                button.GetComponent
                <ChatButtonController>();

            controller.Initialize(
                chat,
                GetAvatar(
                    chat.ChatType
                )
            );
        }
    }

    private void OpenInState()
    {
        CurrentState =
            ChatState.IN;

        ClearContent();

        SetupConversationHeader();

        ConversationDefinition
    conversation =
        ConversationService
        .Instance
        .GetConversation(
            CurrentChat
            .ChatId
        );

        ConversationRenderer
            .SetChat(
                CurrentChat
            );

        ConversationRenderer
            .RenderConversation(
                conversation
            );
    }

    private void SetupWorkHeader()
    {
        HeaderButton.enabled =
            true;

        HeaderButton.interactable =
            true;

        avatarImage.sprite =
            LMPAvatar;

        Title.text =
            "Last Minute Productions";

        Subtitle.text =
            "Jornada X";

        i1.SetActive(true);

        i2.gameObject
            .SetActive(true);

        i2.sprite =
            RedDotIcon;

        HeaderButton.onClick
            .RemoveAllListeners();

        HeaderButton.onClick
            .AddListener(
                OpenWorkChat
            );

        Avatar.onClick
            .RemoveAllListeners();
    }

    private void SetupConversationHeader()
    {
        avatarImage.sprite =
            BackIcon;

        HeaderButton.interactable =
            false;

        HeaderButton.onClick
            .RemoveAllListeners();

        Avatar.onClick
            .RemoveAllListeners();

        Avatar.onClick
            .AddListener(
                CloseChat
            );

        // LMP
        if (CurrentChat == null)
        {
            Title.text =
                "Last Minute Productions";

            Subtitle.text =
                "Jornada X";

            // i1 = pin
            i1.SetActive(true);

            // i2 = trash
            i2.gameObject
                .SetActive(true);

            i2.sprite =
                TrashIcon;

            return;
        }

        // normal chats
        Title.text =
            CurrentChat.DisplayName;

        Subtitle.text =
            CurrentChat.IsPermanent
            ? GenerateLastSeen()
            : "Chat Eventual";

        i1.SetActive(false);

        Sprite icon =
            GetChatIcon(
                CurrentChat
                .ChatType
            );

        if (icon != null)
        {
            i2.gameObject
                .SetActive(true);

            i2.sprite =
                icon;
        }
        else
        {
            i2.gameObject
                .SetActive(false);
        }
    }

    public Sprite GetAvatar(
        ChatType chatType
    )
    {
        switch (chatType)
        {
            case ChatType.Boss:
                return BossAvatar;

            case ChatType.Mom:
                return MomAvatar;

            case ChatType.Jesse:
                return JesseAvatar;

            case ChatType.Caraloco:
                return CaralocoAvatar;

            default:
                return LMPAvatar;
        }
    }

    private Sprite GetChatIcon(
        ChatType type
    )
    {
        switch (type)
        {
            case ChatType.Boss:
            case ChatType.Jesse:
            case ChatType.Lou:
            case ChatType.Gus:
            case ChatType.Eli:
                return LMPIcon;

            case ChatType.Mom:
                return HomeIcon;

            case ChatType.Frank:
                return WarningIcon;

            case ChatType.Unknown:
                return UnknownIcon;

            case ChatType.Guest:
                return MicrophoneIcon;

            case ChatType.Marco:
                return PercentIcon;

            case ChatType.Joaquin:
                return ShakaIcon;

            case ChatType.Caraloco:
                return SixtySevenIcon;

            default:
                return null;
        }
    }

    private string GenerateLastSeen()
    {
        int hour =
            Random.Range(0, 24);

        int minute =
            Random.Range(0, 60);

        return
            $"Ult. vez en linea " +
            $"{hour:00}:{minute:00}";
    }

    private void SpawnBuildingMessage()
    {
        if (
            MessagePrefab == null
        )
            return;

        GameObject msg =
            Instantiate(
                MessagePrefab,
                Content
            );

        TMP_Text text =
            msg.GetComponentInChildren
            <TMP_Text>();

        if (text != null)
        {
            text.text =
                "building...";
        }
    }

    private void ClearContent()
    {
        foreach (
            Transform child
            in Content
        )
        {
            Destroy(
                child.gameObject
            );
        }
    }
}