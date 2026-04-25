using UnityEngine;
using TMPro;

public class PerformanceController : MonoBehaviour
{
    public TextMeshProUGUI xpText;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI chaosText;

    public void LoadResult()
    {
        var result = GameManager.Instance.lastResult;

        xpText.text = "+" + result.xpEarned;
        moneyText.text = "+" + result.moneyEarned;
        chaosText.text = result.chaos + "%";
    }

    public void Continue()
    {
        GameManager.Instance.ApplyResult();
        UIManager.Instance.ShowSuite();
    }
}