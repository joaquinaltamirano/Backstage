using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SuiteController : MonoBehaviour
{
    public TextMeshProUGUI moneyText;

    public TextMeshProUGUI actualXPText;
    public TextMeshProUGUI xpLeftText;
    public TMPro.TextMeshProUGUI titleText;
    public Image xpBar;

    int maxXP = 100;

    public UnityEngine.UI.Image badgeImage;
    public Sprite[] badgeSprites;


    string[] titles = new string[]
{
    "Just a Roadie",
    "Rookie Roadie",
    "Stage Hand",
    "Crew Member",
    "Show Runner"
};

    void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        var player = GameManager.Instance.player;

        moneyText.text = player.money.ToString();

        actualXPText.text = player.currentXP.ToString();
        xpLeftText.text = "/" + maxXP;

        float progress = (float)player.currentXP / maxXP;
        xpBar.fillAmount = progress;

        int levelIndex = GameManager.Instance.player.level - 1;

        // evitar crash si pasa de 5
        if (levelIndex >= badgeSprites.Length)
            levelIndex = badgeSprites.Length - 1;

        // badge
        badgeImage.sprite = badgeSprites[levelIndex];

        // título
        titleText.text = titles[levelIndex];
    }
}