using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SuiteController : MonoBehaviour
{
    public TextMeshProUGUI moneyText;

    public TextMeshProUGUI actualXPText;
    public TextMeshProUGUI xpLeftText;

    public Image xpBar;

    int maxXP = 100;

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
    }
}