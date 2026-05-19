using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChatPanelController : MonoBehaviour
{
    public enum ChatState { OUT, IN }
    ChatState currentState;

    [Header("Prefabs")]
    public GameObject chatButtonPrefab;
    public GameObject messageEnemyPrefab;
    public GameObject messagePlayerPrefab;
    public GameObject optionVerticalPrefab;
    public GameObject optionHorizontalPrefab;

    [Header("Sprites")]
    public Sprite bossAvatar;
    public Sprite playerAvatar;
    public Sprite companyLogo;
    public Sprite backIcon;
    public Sprite pinIcon;
    public Sprite trashIcon;
    public Sprite notifIcon;
    public Sprite optionsIcon;

    [Header("Chat Avatars")]
    public Sprite[] chatAvatars;

    [Header("Header UI (FIJO)")]
    public Image headerAvatar;
    public TextMeshProUGUI headerTitle;
    public TextMeshProUGUI headerSubtitle;
    public Button headerButton;
    public Image headerIcon1;
    public Image headerIcon2;

    [Header("References")]
    public Transform container;
    public ScrollRect scrollRect;

    int selectedChatIndex = -1;

    void OnEnable()
    {
        SetState(ChatState.OUT);
    }

    public void SetState(ChatState state)
    {
        currentState = state;
        ClearContainer();

        if (state == ChatState.OUT)
        {
            SetupHeader("Last Minute Productions", true, true);
            LoadChatList();
        }
        else
        {
            LoadConversation();
        }
    }

    // =========================
    // HEADER
    // =========================

    void SetupHeader(string title, bool isWorkChat, bool isRoot = false)
    {
        if (headerAvatar == null ||
            headerTitle == null ||
            headerSubtitle == null ||
            headerButton == null ||
            headerIcon1 == null ||
            headerIcon2 == null)
        {
            Debug.LogError("HEADER MAL CONFIGURADO");
            return;
        }

        headerTitle.text = title;
        headerSubtitle.text = isWorkChat ? "Jornada " + GameManager.Instance.jornada : "";

        // Avatar
        headerAvatar.sprite = isRoot ? companyLogo : backIcon;

        // RESET
        headerButton.onClick.RemoveAllListeners();
        headerIcon1.sprite = pinIcon;
        headerIcon2.gameObject.SetActive(false);

        // CLICK
        if (isRoot)
        {
            headerButton.onClick.AddListener(() =>
            {
                selectedChatIndex = 0;
                SetState(ChatState.IN);
            });
        }
        else
        {
            headerButton.onClick.AddListener(() =>
            {
                SetState(ChatState.OUT);
            });
        }

        // ICONOS
        if (isRoot) return;

        if (isWorkChat)
        {
            headerIcon1.sprite = pinIcon;
            headerIcon1.gameObject.SetActive(true);

            headerIcon2.sprite = trashIcon;
            headerIcon2.gameObject.SetActive(true);
        }
        else
        {
            headerIcon1.sprite = optionsIcon;
            headerIcon1.gameObject.SetActive(true);
        }
    }

    // =========================
    // OUT
    // =========================

    void LoadChatList()
    {
        string[] chats = { "Jefe", "Mama", "Amor", "Jesse" };

        for (int i = 0; i < chats.Length; i++)
        {
            int index = i;
            var go = Instantiate(chatButtonPrefab, container);

            var texts = go.GetComponentsInChildren<TextMeshProUGUI>();
            if (texts.Length > 0)
                texts[0].text = chats[i];

            // Avatar
            var pic = go.transform.Find("Picture")?.GetComponent<Image>();
            if (pic != null)
            {
                pic.sprite = (chatAvatars != null && i < chatAvatars.Length)
                    ? chatAvatars[i]
                    : companyLogo;
            }

            // Click
            var btn = go.transform.Find("Border")?.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() =>
                {
                    selectedChatIndex = index + 1;
                    SetState(ChatState.IN);
                });
            }
        }
    }

    // =========================
    // IN
    // =========================

    void LoadConversation()
    {
        if (selectedChatIndex == 0)
        {
            SetupHeader("Last Minute Productions", true, false); // FIX
            StartWorkChat();
        }
        else
        {
            SetupHeader("Contacto", false, false); // FIX
            CreateEnemyMessage("Chat en construcción...");
        }
    }

    void StartWorkChat()
    {
        CreateEnemyMessage("¡Muchachos! Me dan una mano esta noche?");

        CreateOption("Si, jefecito!", () =>
        {
            ShowEventOptions();
            CreateEnemyMessage("Esa es la actitud! Elijan evento:");
        });

        CreateOption("No estoy seguro...", () =>
        {
            ShowEventOptions();
            CreateEnemyMessage("Estas seguro? Ja! Elijan sabiamente:");
        });

        CreateOption("Que mas da", () =>
        {
            ShowEventOptions();
            CreateEnemyMessage("Brindo por mas empleados como vos");
        });
    }

    void ShowEventOptions()
    {
        ClearOptions();

        string[] options = { "SHOW DE ROCK", "STAND UP", "PELEA DE BOXEO" };

        CreateHorizontalOptions(options, (index) =>
        {
            GameManager.Instance.SetEvent(options[index], options[index]);
            UIManager.Instance.ShowSimulation();
        });
    }

    // =========================
    // UI CREATION
    // =========================

    void CreateEnemyMessage(string text)
    {
        var go = Instantiate(messageEnemyPrefab, container);

        go.GetComponentInChildren<TextMeshProUGUI>().text = text;

        var avatar = go.transform.Find("Avatar/Picture")?.GetComponent<Image>();
        if (avatar != null)
        {
            avatar.sprite = (selectedChatIndex != 0 &&
                             chatAvatars != null &&
                             selectedChatIndex < chatAvatars.Length)
                             ? chatAvatars[selectedChatIndex]
                             : bossAvatar;
        }

        ScrollToBottom();
    }

    void CreatePlayerMessage(string text)
    {
        var go = Instantiate(messagePlayerPrefab, container);

        go.GetComponentInChildren<TextMeshProUGUI>().text = text;

        var avatar = go.transform.Find("Avatar/Picture")?.GetComponent<Image>();
        if (avatar != null)
            avatar.sprite = playerAvatar;

        ScrollToBottom();
    }

    void CreateOption(string text, System.Action onClick)
    {
        var go = Instantiate(optionVerticalPrefab, container);

        go.GetComponentInChildren<TextMeshProUGUI>().text = text;

        var btn = go.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                ClearOptions();
                CreatePlayerMessage(text);
                onClick.Invoke();
            });
        }

        ScrollToBottom();
    }

    void CreateHorizontalOptions(string[] texts, System.Action<int> onClick)
    {
        var go = Instantiate(optionHorizontalPrefab, container);
        var buttons = go.GetComponentsInChildren<Button>();

        for (int i = 0; i < buttons.Length; i++)
        {
            if (i >= texts.Length)
            {
                buttons[i].gameObject.SetActive(false);
                continue;
            }

            int index = i;
            buttons[i].GetComponentInChildren<TextMeshProUGUI>().text = texts[i];
            buttons[i].onClick.RemoveAllListeners();
            buttons[i].onClick.AddListener(() => onClick(index));
        }

        ScrollToBottom();
    }

    // =========================
    // CLEAN
    // =========================

    void ClearContainer()
    {
        for (int i = container.childCount - 1; i >= 0; i--)
            Destroy(container.GetChild(i).gameObject);
    }

    void ClearOptions()
    {
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            if (container.GetChild(i).GetComponent<Button>() != null)
                Destroy(container.GetChild(i).gameObject);
        }
    }

    void ScrollToBottom()
    {
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }
}