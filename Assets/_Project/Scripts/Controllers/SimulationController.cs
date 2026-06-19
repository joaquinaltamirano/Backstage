using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SimulationController : MonoBehaviour
{
    [Header("Event Info")]
    [SerializeField] private TMP_Text eventText;
    [SerializeField] private TMP_Text durationText;
    [SerializeField] private TMP_Text difficultyText;
    [SerializeField] private TMP_Text coinRewardText;

    [Header("Run Result")]
    [SerializeField] private Slider chaosSlider;

    [SerializeField] private TMP_Text totalIncidentsText;

    [SerializeField] private TMP_InputField solvedInput;
    [SerializeField] private TMP_InputField failedMinigamesInput;

    [Header("Buttons")]
    [SerializeField] private Button perfectButton;
    [SerializeField] private Button mediumButton;
    [SerializeField] private Button disasterButton;
    [SerializeField] private Button randomButton;
    [SerializeField] private Button simulateButton;

    private EventData currentEvent;

    private int totalIncidents;

    private void Start()
    {
        currentEvent =
            GameManager.Instance.SelectedEvent;

        if (currentEvent == null)
            return;

        eventText.text =
            currentEvent.EventName;

        durationText.text =
            $"{currentEvent.DurationMinutes} min";

        difficultyText.text =
            currentEvent.Difficulty.ToString();

        coinRewardText.text =
            currentEvent.CoinReward.ToString();

        totalIncidents =
            GetTotalIncidents();

        totalIncidentsText.text =
            totalIncidents.ToString();

        perfectButton.onClick.AddListener(SetPerfectRun);
        mediumButton.onClick.AddListener(SetMediumRun);
        disasterButton.onClick.AddListener(SetDisasterRun);
        randomButton.onClick.AddListener(SetRandomRun);

        simulateButton.onClick.AddListener(SimulateRun);

        SetMediumRun();
    }

    private void SimulateRun()
    {
        int resolved =
            int.Parse(solvedInput.text);

        resolved =
            Mathf.Clamp(
                resolved,
                0,
                totalIncidents
            );

        int failedMinigames =
            int.Parse(
                failedMinigamesInput.text
            );

        int failed =
            totalIncidents - resolved;

        int chaos =
            Mathf.RoundToInt(
                chaosSlider.value
            );

        bool suspended =
            chaos >= 100;

        PerformanceResultData result =
            new PerformanceResultData();

        result.TotalIncidents =
            totalIncidents;

        result.ResolvedIncidents =
            resolved;

        result.FailedIncidents =
            failed;

        result.FailedMinigames =
            failedMinigames;

        result.FinalChaos =
            chaos;

        result.WasSuspended =
            suspended;

        result.CoinReward =
            currentEvent.CoinReward;

        result.XPReward =
            CalculateXP(
                resolved,
                failed,
                failedMinigames,
                chaos,
                suspended
            );

        GameManager.Instance
            .CurrentRunResult = result;

        ScreenManager.Instance
            .OpenPerformance();
    }

    private int CalculateXP(
    int resolved,
    int failed,
    int failedMinigames,
    int chaos,
    bool suspended
)
    {
        int xp =
            resolved * 10
            - failed * 4
            - failedMinigames * 2;

        if (chaos <= 20)
            xp += 20;

        if (chaos <= 10)
            xp += 10;

        if (suspended)
            xp /= 2;

        return Mathf.Max(0, xp);
    }

    private int GetTotalIncidents()
    {
        switch (currentEvent.Difficulty)
        {
            case EventDifficulty.Easy:
                return 6;

            case EventDifficulty.Medium:
                return 10;

            case EventDifficulty.Hard:
                return 15;

            default:
                return 20;
        }
    }

    private void SetPerfectRun()
    {
        chaosSlider.value = 5;

        solvedInput.text =
            totalIncidents.ToString();

        failedMinigamesInput.text = "0";
    }

    private void SetMediumRun()
    {
        chaosSlider.value = 40;

        solvedInput.text =
            Mathf.RoundToInt(
                totalIncidents * 0.7f
            ).ToString();

        failedMinigamesInput.text = "2";
    }

    private void SetDisasterRun()
    {
        chaosSlider.value = 100;

        solvedInput.text =
            Mathf.RoundToInt(
                totalIncidents * 0.3f
            ).ToString();

        failedMinigamesInput.text = "5";
    }

    private void SetRandomRun()
    {
        chaosSlider.value =
            Random.Range(5, 101);

        solvedInput.text =
            Random.Range(
                totalIncidents / 2,
                totalIncidents + 1
            ).ToString();

        failedMinigamesInput.text =
            Random.Range(0, 6)
            .ToString();
    }
}