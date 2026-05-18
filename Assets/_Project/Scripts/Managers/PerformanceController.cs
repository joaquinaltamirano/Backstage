using UnityEngine;
using TMPro;

public class PerformanceController : MonoBehaviour
{
    public TextMeshProUGUI xpResultText;
    public TextMeshProUGUI moneyResultText;
    public TextMeshProUGUI chaosText;
    public TextMeshProUGUI actualXPText;
    public UnityEngine.UI.Image xpBar;
    public UnityEngine.UI.Image badgeImage;
    public TMPro.TextMeshProUGUI titleText;
    public Sprite[] badgeSprites;

    [Header("Comments")]
    public Transform commentsContainer;
    public GameObject commentPrefab;
    public Sprite[] commentAvatars;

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
        var gm = GameManager.Instance;
        var result = gm.lastResult;

        // resultados
        xpResultText.text = "+" + result.xpEarned;
        moneyResultText.text = "+" + result.moneyEarned;
        chaosText.text = result.chaos + "%";

        // SIMULACIÓN (preview sin aplicar)
        int tempXP = gm.player.currentXP + result.xpEarned;
        int tempLevel = gm.player.level;

        while (tempXP >= maxXP)
        {
            tempXP -= maxXP;
            tempLevel++;
        }

        // XP UI
        actualXPText.text = tempXP.ToString();
        xpBar.fillAmount = (float)tempXP / maxXP;

        // badge + título
        int index = tempLevel - 1;

        if (index >= badgeSprites.Length)
            index = badgeSprites.Length - 1;

        badgeImage.sprite = badgeSprites[index];
        titleText.text = titles[index];

        // debug level up
        if (tempLevel > gm.player.level)
        {
            Debug.Log("LEVEL UP!");
        }

        LoadComments();
    }
    void LoadComments()
    {
        // limpiar
        for (int i = commentsContainer.childCount - 1; i >= 0; i--)
            Destroy(commentsContainer.GetChild(i).gameObject);

        int amount = Random.Range(1, 4);

        for (int i = 0; i < amount; i++)
        {
            var go = Instantiate(commentPrefab, commentsContainer);

            var avatar = go.transform.Find("Avatar/Picture").GetComponent<UnityEngine.UI.Image>();

            if (commentAvatars != null && commentAvatars.Length > 0)
            {
                avatar.sprite = commentAvatars[Random.Range(0, commentAvatars.Length)];
            }

            var texts = go.GetComponentsInChildren<TextMeshProUGUI>();

            texts[0].text = "User_" + Random.Range(100, 999);
            texts[1].text = GetRandomComment();
            texts[2].text = Random.Range(0, 99).ToString();
            texts[3].text = Random.Range(0, 99).ToString();
        }
    }

    string GetRandomComment()
    {
        string[] comments =
        {
        "Increíble show!",
        "Muy flojo...",
        "El sonido fue terrible",
        "La rompieron 🔥",
        "Podría haber sido mejor"
    };

        return comments[Random.Range(0, comments.Length)];
    }

    public void Continue()
    {
        GameManager.Instance.ApplyResult();

        UIManager.Instance.ShowSuite();

        suiteController.Refresh();
    }
}