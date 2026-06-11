using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SuiteController : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private Button backButton;
    [SerializeField] private Button moneyButton;
    [SerializeField] private Button roadieButton;
    [SerializeField] private Button shopButton;

    [Header("XP Panel")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text badgeTitleText;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private Image xpBar;
    [SerializeField] private Button infoButton;

    [Header("Chat")]
    [SerializeField] private Transform chatContent;

    private void Start()
    {
        RefreshSuite();
    }

    public void RefreshSuite()
    {
        Debug.Log("Refreshing Suite...");
    }
}
