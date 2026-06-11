using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PerformanceController : MonoBehaviour
{
    [Header("Reward Panel")]
    [SerializeField]
    private TMP_Text coinsText;

    [SerializeField]
    private TMP_Text xpText;

    [SerializeField]
    private TMP_Text chaosText;

    [Header("Comments")]
    [SerializeField]
    private Transform commentSection;

    [Header("Buttons")]
    [SerializeField]
    private Button continueButton;

    private void Start()
    {
        continueButton.onClick
            .AddListener(
                OnContinue
            );
    }

    private void OnEnable()
    {
        RefreshPerformance();
    }

    public void RefreshPerformance()
    {
        PerformanceResultData result =
            GameManager.Instance
            .CurrentRunResult;

        if (result == null)
        {
            Debug.LogWarning(
                "No performance result found."
            );

            return;
        }

        coinsText.text =
            "+" +
            result.CoinReward;

        xpText.text =
            "+" +
            result.XPReward;

        chaosText.text =
            result.FinalChaos
            + "%";

        Debug.Log(
            "Performance refreshed."
        );
    }

    private void OnContinue()
    {
        Debug.Log(
            "Processing progression..."
        );

        ProgressionManager.Instance
            .ProcessRunRewards();

        Debug.Log(
            "Returning to Suite..."
        );

        ScreenManager.Instance
            .OpenSuite();
    }
}