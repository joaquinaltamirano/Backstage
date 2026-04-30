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

    [Header("Prefabs")]
    public GameObject messageEnemyPrefab;
    public GameObject messagePlayerPrefab;
    public GameObject optionPrefab;

    [Header("References")]
    public Transform container; // Content del ScrollView
    public ScrollRect scrollRect;

    int jornada = 1;

    void Start()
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
        subtitleText.text = "Jornada " + jornada;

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

        CreateOption("Voy con todo", () =>
        {
            CreateEnemyMessage("Esa es la actitud.");
            ShowEventOptions();
        });

        CreateOption("No estoy seguro...", () =>
        {
            CreateEnemyMessage("Confío en vos igual.");
            ShowEventOptions();
        });
    }

    void ShowEventOptions()
    {
        ClearOptions();

        CreateOption("Show de Rock", () => StartEvent("Show de Rock", "Rock"));
        CreateOption("Festival Indie", () => StartEvent("Festival Indie", "Indie"));
        CreateOption("Evento Electrónico", () => StartEvent("Electrónico", "Electronic"));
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

        ScrollToBottom();
    }

    void CreatePlayerMessage(string text)
    {
        var go = Instantiate(messagePlayerPrefab, container);

        var tmp = go.GetComponentInChildren<TextMeshProUGUI>();
        tmp.text = text;

        ScrollToBottom();
    }

    void CreateOption(string text, System.Action onClick)
    {
        var go = Instantiate(optionPrefab, container);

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