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

    private Image avatarImage;

    private void Awake()
    {
        Instance = this;

        avatarImage =
            Avatar.GetComponent<Image>();
    }

    private void Start()
    {
        LoadChats();

        OpenOutState();
    }

    private void LoadChats()
    {
        FixedChats.Clear();

        FixedChats.Add(new ChatData()
        {
            ChatId = "BOSS",
            DisplayName = "Jefe",
            ChatType = ChatType.Boss,
            IsPermanent = true,
            IsUnlocked = true,
            HasUnreadMessages = true
        });

        FixedChats.Add(new ChatData()
        {
            ChatId = "MOM",
            DisplayName = "Mamá",
            ChatType = ChatType.Mom,
            IsPermanent = true,
            IsUnlocked = true,
            HasUnreadMessages = false
        });

        FixedChats.Add(new ChatData()
        {
            ChatId = "JESSE",
            DisplayName = "Jesse",
            ChatType = ChatType.Jesse,
            IsPermanent = true,
            IsUnlocked = true,
            HasUnreadMessages = true
        });

        // Eventual test
        FixedChats.Add(new ChatData()
        {
            ChatId = "CARALOCO",
            DisplayName = "Caraloco",
            ChatType = ChatType.Caraloco,
            IsPermanent = false,
            IsUnlocked = true,
            HasUnreadMessages = true
        });
    }

    public void OpenWorkChat()
    {
        ScreenManager.Instance
        .OpenScreen(
            ScreenManager
            .ScreenType
            .Simulation
        );
    }

    public void OpenChat(ChatData chat)
    {
        CurrentChat = chat;
        lastOpenedChat = chat;

        chat.HasUnreadMessages =
            false;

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

        foreach (
            ChatData chat
            in FixedChats
        )
        {
            if (!chat.IsUnlocked)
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

        SpawnBuildingMessage();
    }

    private void SetupWorkHeader()
    {
        avatarImage.sprite =
            LMPAvatar;

        Title.text =
            "Last Minute Productions";

        Subtitle.text =
            "Jornada X";

        // i1 = pin
        i1.SetActive(true);

        // i2 = red dot
        i2.gameObject
            .SetActive(true);

        i2.sprite =
            RedDotIcon;

        HeaderButton.interactable =
            true;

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

        // kill header completely
        HeaderButton.enabled =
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

    private Sprite GetAvatar(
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