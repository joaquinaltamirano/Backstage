using UnityEngine;
using TMPro;

public class PerformanceController : MonoBehaviour
{
    public TextMeshProUGUI xpResultText;
    public TextMeshProUGUI moneyResultText;
    public TextMeshProUGUI chaosText;
    public TextMeshProUGUI actualXPText;
    public TextMeshProUGUI xpLeftText;
    public UnityEngine.UI.Image xpBar;
    public UnityEngine.UI.Image badgeImage;
    public TMPro.TextMeshProUGUI titleText;
    public Sprite[] badgeSprites;

    public GameObject commentPrefab;
    public Transform commentsContainer;

    public Sprite[] avatars;

    int maxXP = 100;

    string[] titles = new string[]
{
    "Just a Roadie",
    "Rookie Roadie",
    "Stage Hand",
    "Crew Member",
    "Show Runner"
};

    public SuiteController suiteController;

    public void LoadResult()
    {
        var player = GameManager.Instance.player;
        var result = GameManager.Instance.lastResult;

        // resultados
        xpResultText.text = "+" + result.xpEarned;
        moneyResultText.text = "+" + result.moneyEarned;
        chaosText.text = result.chaos + "%";

        // SIMULACIÓN
        int tempXP = player.currentXP + result.xpEarned;
        int tempLevel = player.level;

        while (tempXP >= maxXP)
        {
            tempXP -= maxXP;
            tempLevel++;
        }

        // actualizar XP UI
        actualXPText.text = tempXP.ToString();
        xpLeftText.text = "/" + maxXP;
        xpBar.fillAmount = (float)tempXP / maxXP;

        // actualizar badge + título
        int index = tempLevel - 1;

        if (index >= badgeSprites.Length)
            index = badgeSprites.Length - 1;

        badgeImage.sprite = badgeSprites[index];
        titleText.text = titles[index];

        // opcional: aviso de level up
        if (tempLevel > player.level)
        {
            Debug.Log("LEVEL UP EN PERFORMANCE!");
        }
    }

    void GenerateComments()
    {
        ClearComments();

        int amount = Random.Range(1, 4); // 1 a 3

        for (int i = 0; i < amount; i++)
        {
            CreateComment();
        }
    }

    void CreateComment()
    {
        var go = Instantiate(commentPrefab, commentsContainer);

        // TEXTO
        var texto = go.transform.Find("Comment/Texto")
            .GetComponent<TMPro.TextMeshProUGUI>();

        // LIKES
        var likes = go.transform.Find("Comment/Interactions/Label_Likes")
            .GetComponent<TMPro.TextMeshProUGUI>();

        // COMMENTS
        var comments = go.transform.Find("Comment/Interactions/Label_Comments")
            .GetComponent<TMPro.TextMeshProUGUI>();

        // AVATAR
        var avatar = go.transform.Find("Avatar/Picture")
            .GetComponent<UnityEngine.UI.Image>();

        // DATA FAKE
        string[] mensajes = new string[]
        {
        "La rompieron toda.",
        "Muy flojo el evento.",
        "Podria haber sido mejor.",
        "Un desastre total.",
        "Increíble organizacion."
        };

        texto.text = mensajes[Random.Range(0, mensajes.Length)];

        likes.text = Random.Range(5, 99).ToString();
        comments.text = Random.Range(1, 50).ToString();

        avatar.sprite = avatars[Random.Range(0, avatars.Length)];
    }

    void ClearComments()
    {
        foreach (Transform child in commentsContainer)
            Destroy(child.gameObject);
    }

    void OnEnable()
    {
        GenerateComments();
    }

    public void Continue()
    {
        GameManager.Instance.ApplyResult();

        UIManager.Instance.ShowSuite();

        suiteController.Refresh();
    }
}