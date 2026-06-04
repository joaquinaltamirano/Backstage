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

    [Header("Header")]
    public Button HeaderButton;
    public Button Avatar;

    public TMP_Text Title;
    public TMP_Text Subtitle;

    public GameObject i1;
    public GameObject i2;

    [Header("Sprites")]
    public Sprite LMPAvatar;
    public Sprite BackIcon;

    public Sprite BossAvatar;
    public Sprite MomAvatar;
    public Sprite JesseAvatar;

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
    }

    public void OpenWorkChat()
    {
        CurrentChat = null;

        Debug.Log(
            "Opened LMP"
        );

        OpenInState();
    }

    public void OpenChat(ChatData chat)
    {
        CurrentChat = chat;

        Debug.Log(
            "Opened: " +
            chat.DisplayName
        );

        OpenInState();
    }

    public void CloseChat()
    {
        CurrentChat = null;

        Debug.Log(
            "Back to OUT"
        );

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

        i1.SetActive(true);
        i2.SetActive(false);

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

        if (CurrentChat == null)
        {
            Title.text =
                "Last Minute Productions";

            Subtitle.text =
                "Work Chat";
        }
        else
        {
            Title.text =
                CurrentChat.DisplayName;

            Subtitle.text =
                CurrentChat.ChatType
                    .ToString();
        }

        i1.SetActive(false);

        i2.SetActive(
            CurrentChat != null
            && CurrentChat
                .HasUnreadMessages
        );

        HeaderButton.interactable =
            false;

        Avatar.onClick
            .RemoveAllListeners();

        Avatar.onClick
            .AddListener(
                CloseChat
            );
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

            default:
                return LMPAvatar;
        }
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