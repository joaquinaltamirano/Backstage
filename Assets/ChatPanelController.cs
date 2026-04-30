using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChatPanelController : MonoBehaviour
{
    public enum ChatState { OUT, IN }
    ChatState currentState;

    [Header("Header")]
    public Button avatarButton;
    public Image avatarImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI subtitleText;
  //  public Image icon1Image;
  //  public Image icon2Image;

    [Header("Sprites")]
    public Sprite companyLogo;
    public Sprite backIcon;
    public Sprite pinIcon;
    public Sprite notifIcon;
    public Sprite trashIcon;
    public Sprite bossAvatar;
    public Sprite playerAvatar;

    [Header("Prefabs")]
    public GameObject messageEnemyPrefab;
    public GameObject messagePlayerPrefab;
    public GameObject optionVerticalPrefab;
    public GameObject optionHorizontalPrefab;

    [Header("References")]
    public Transform container; // Content del ScrollView
    public ScrollRect scrollRect;

    int jornada = 1;

    void Start()
    {
        SetState(ChatState.OUT);
    }

    void OnEnable()
    {
        SetState(ChatState.OUT);
    }

    public void SetState(ChatState state)
    {
        currentState = state;

        if (state == ChatState.OUT)
            SetupOUT();
        else
            SetupIN();
    }

    void SetupOUT()
    {
        avatarImage.sprite = companyLogo;
        avatarButton.onClick.RemoveAllListeners();
        avatarButton.onClick.AddListener(() => SetState(ChatState.IN));

        nameText.text = "Last Minute Productions";
        subtitleText.text = "Nuevo mensaje disponible...";

     //   icon1Image.sprite = pinIcon;
     //   icon2Image.sprite = notifIcon;

        ClearContainer();
    }

    void SetupIN()
    {
        avatarImage.sprite = backIcon;
        avatarButton.onClick.RemoveAllListeners();
        avatarButton.onClick.AddListener(() => SetState(ChatState.OUT));

        nameText.text = "Last Minute Productions";
        subtitleText.text = "Jornada " + GameManager.Instance.jornada;

        //   icon1Image.sprite = pinIcon;
        //  icon2Image.sprite = trashIcon;

        ClearContainer();
        StartConversation();
    }

    // =========================
    // CONVERSACIÓN
    // =========================

    void StartConversation()
    {
        CreateEnemyMessage("Necesito que cubras el evento de esta noche.");

        CreateOption("Si, jefecito!", () =>
        {
            CreateEnemyMessage("Esa es la actitud!");
            ShowEventOptions();
            CreateEnemyMessage("Va a haber pizza despues del evento");
        });

        CreateOption("No estoy seguro...", () =>
        {
            CreateEnemyMessage("¿Seguro? Ja! Aca estan los eventos:");
            ShowEventOptions();
            CreateEnemyMessage("Tengan cuidado con lo que hacen");
        });

        CreateOption("Okey", () =>
        {
            CreateEnemyMessage("Elijan evento muchachos");
            ShowEventOptions();
            CreateEnemyMessage("Me voy a dormir una siesta. Despues hablamos");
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
            string eventName = "";
            string eventType = "";

            switch (index)
            {
                case 0:
                    eventName = "SHOW DE ROCK";
                    eventType = "Rock";
                    break;
                case 1:
                    eventName = "STAND UP";
                    eventType = "Indie";
                    break;
                case 2:
                    eventName = "PELEA DE BOXEO";
                    eventType = "Electronic";
                    break;
            }
            if (eventName != "")
            {
                StartEvent(eventName, eventType);
            }
        });
    }

    void StartEvent(string name, string type)
    {
        GameManager.Instance.SetEvent(name, type);
        UIManager.Instance.ShowSimulation();
    }

    // =========================
    // CREACIÓN DE UI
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
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() =>
        {
            ClearOptions();
            CreatePlayerMessage(text);
            onClick.Invoke();
        });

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
            {
                Destroy(child.gameObject);
            }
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

    // =========================
    // EXTERNOS
    // =========================

    public void OpenChat()
    {
        SetState(ChatState.IN);
    }

    public void CloseChat()
    {
        SetState(ChatState.OUT);
    }
}