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
    public Sprite trashIcon;
    public Sprite notifIcon;

    [Header("Chat Avatars")]
    public Sprite[] chatAvatars;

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
            LoadChatList();
        else
            LoadConversation();
    }

    // =========================
    // OUT → LISTA DE CHATS
    // =========================

    void LoadChatList()
    {
        string[] chats = new string[]
        {
            "Last Minute Productions",
            "Amigo",
            "Mama",
            "Amor",
            "Random"
        };

        for (int i = 0; i < chats.Length; i++)
        {
            int index = i;
            var go = Instantiate(chatButtonPrefab, container);

            // TEXTO
            var texts = go.GetComponentsInChildren<TextMeshProUGUI>();
            if (texts.Length > 0)
                texts[0].text = chats[i];

            // AVATAR
            Transform pic = go.transform.Find("Picture");
            if (pic != null)
            {
                var img = pic.GetComponent<Image>();
                if (img != null)
                {
                    if (chatAvatars != null && i < chatAvatars.Length)
                        img.sprite = chatAvatars[i];
                    else
                        img.sprite = companyLogo;
                }
            }

            // BOTÓN (Border)
            Transform border = go.transform.Find("Border");
            if (border != null)
            {
                var btn = border.GetComponent<Button>();
                if (btn != null)
                {
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(() =>
                    {
                        selectedChatIndex = index;
                        SetState(ChatState.IN);
                    });
                }
            }
        }
    }

    // =========================
    // IN → CONVERSACIÓN
    // =========================

    void LoadConversation()
    {
        if (selectedChatIndex == 0)
        {
            CreateChatHeader("Last Minute Productions", true);
            StartWorkChat();
        }
        else
        {
            CreateChatHeader("Chat", false);
            CreateEnemyMessage("Chat en construcción...");
        }
    }

    void CreateChatHeader(string title, bool isWorkChat)
    {
        var go = Instantiate(chatButtonPrefab, container);

        var texts = go.GetComponentsInChildren<TextMeshProUGUI>();

        if (texts.Length > 0)
            texts[0].text = title;

        if (texts.Length > 1)
        {
            texts[1].text = isWorkChat
                ? "Jornada " + GameManager.Instance.jornada
                : "En linea";
        }

        // Avatar = BACK
        var avatar = go.transform.Find("Picture").GetComponent<Image>();
        avatar.sprite = backIcon;

        // Click → volver a OUT
        var btn = go.transform.Find("Border").GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() =>
        {
            SetState(ChatState.OUT);
        });

        // Iconos (si existen)
        var images = go.GetComponentsInChildren<Image>();
        foreach (var img in images)
        {
            if (img.name.ToLower().Contains("icon"))
            {
                img.sprite = isWorkChat ? trashIcon : notifIcon;
            }
        }
    }

    void StartWorkChat()
    {
        CreateEnemyMessage("¡Muchachos! Me dan una mano esta noche?");

        CreateOption("Si, jefecito!", () =>
        {
            CreateEnemyMessage("Esa es la actitud! Elijan evento:");
            ShowEventOptions();
            CreateEnemyMessage("A la salida habrá cerveza para todos");
        });

        CreateOption("No estoy seguro...", () =>
        {
            CreateEnemyMessage("Estas seguro? Ja! Elijan sabiamente:");
            ShowEventOptions();
            CreateEnemyMessage("Me voy a dormir una siesta. Despues hablamos");
        });

        CreateOption("Que mas da", () =>
        {
            CreateEnemyMessage("Brindo por mas empleados como vos");
            ShowEventOptions();
            CreateEnemyMessage("Suerte a todos");
        });
    }

    void ShowEventOptions()
    {
        ClearOptions();

        string[] options = new string[]
        {
            "SHOW DE ROCK",
            "STAND UP",
            "PELEA DE BOXEO"
        };

        CreateHorizontalOptions(options, (index) =>
        {
            string name = options[index];
            GameManager.Instance.SetEvent(name, name);
            UIManager.Instance.ShowSimulation();
        });
    }

    // =========================
    // CREACIÓN UI
    // =========================

    void CreateEnemyMessage(string text)
    {
        var go = Instantiate(messageEnemyPrefab, container);

        var tmp = go.GetComponentInChildren<TextMeshProUGUI>();
        tmp.text = text;

        var avatar = go.transform.Find("Avatar/Picture").GetComponent<Image>();
        avatar.sprite = bossAvatar;

        ScrollToBottom();
    }

    void CreatePlayerMessage(string text)
    {
        var go = Instantiate(messagePlayerPrefab, container);

        var tmp = go.GetComponentInChildren<TextMeshProUGUI>();
        tmp.text = text;

        var avatar = go.transform.Find("Avatar/Picture").GetComponent<Image>();
        avatar.sprite = playerAvatar;

        ScrollToBottom();
    }

    void CreateOption(string text, System.Action onClick)
    {
        var go = Instantiate(optionVerticalPrefab, container);

        var tmp = go.GetComponentInChildren<TextMeshProUGUI>();
        tmp.text = text;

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

            var tmp = buttons[i].GetComponentInChildren<TextMeshProUGUI>();
            tmp.text = texts[i];

            buttons[i].onClick.RemoveAllListeners();
            buttons[i].onClick.AddListener(() => onClick(index));
        }

        ScrollToBottom();
    }

    // =========================
    // LIMPIEZA
    // =========================

    void ClearContainer()
    {
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            Destroy(container.GetChild(i).gameObject);
        }
    }

    void ClearOptions()
    {
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            var child = container.GetChild(i);
            if (child.GetComponent<Button>() != null)
                Destroy(child.gameObject);
        }
    }

    // =========================
    // SCROLL
    // =========================

    void ScrollToBottom()
    {
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }
}