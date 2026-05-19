using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SuiteController : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI xpText;
    public Image xpBar;
    public Image badgeImage;
    public TextMeshProUGUI titleText;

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

    public void Refresh()
    {
        var player = GameManager.Instance.player;

        // MONEY
        moneyText.text = player.money.ToString();

        // XP
        xpText.text = player.currentXP.ToString();
        xpBar.fillAmount = (float)player.currentXP / maxXP;

        // LEVEL → badge + title
        int index = player.level - 1;

        if (index >= badgeSprites.Length)
            index = badgeSprites.Length - 1;

        badgeImage.sprite = badgeSprites[index];
        titleText.text = titles[index];
    }
}