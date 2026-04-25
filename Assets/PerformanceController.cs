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

    public void Continue()
    {
        GameManager.Instance.ApplyResult();

        UIManager.Instance.ShowSuite();

        suiteController.Refresh();
    }
}