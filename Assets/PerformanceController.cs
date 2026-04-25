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

    int maxXP = 100;

    public SuiteController suiteController;

    public void LoadResult()
    {
        var player = GameManager.Instance.player;
        var result = GameManager.Instance.lastResult;

        // resultados
        xpResultText.text = "+" + result.xpEarned;
        moneyResultText.text = "+" + result.moneyEarned;
        chaosText.text = result.chaos + "%";

        // estado actual (ANTES de aplicar)
        int currentXP = player.currentXP;
        int newXP = currentXP + result.xpEarned;

        // clamp para evitar pasar de 100 por ahora
        if (newXP > maxXP) newXP = maxXP;

        actualXPText.text = newXP.ToString();
        xpLeftText.text = "/" + maxXP;

        float progress = (float)newXP / maxXP;
        xpBar.fillAmount = progress;
    }

    public void Continue()
    {
        GameManager.Instance.ApplyResult();

        UIManager.Instance.ShowSuite();

        suiteController.Refresh();
    }
}