using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SimulationController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text eventText;
    [SerializeField] private TMP_Text durationText;
    [SerializeField] private TMP_Text difficultyText;
    [SerializeField] private TMP_Text totalIncidentsText;
    [SerializeField] private TMP_Text solvedIncidentsText;

    [Header("Buttons")]
    [SerializeField] private Button simulateButton;

    private void Start()
    {
        EventData evt =
        GameManager
        .Instance
        .SelectedEvent;

        if (evt != null)
        {
            eventText.text =
                evt.EventName;

            durationText.text =
                $"{evt.DurationMinutes} min";

            difficultyText.text =
                evt.Difficulty
                .ToString();

        }

        simulateButton.onClick.AddListener(SimulateRun);
    }

    private void SimulateRun()
    {
        Debug.Log("Simulating fake run...");

        PerformanceResultData fakeResult = new PerformanceResultData
        {
            XPReward = 50,
            CoinReward = Random.Range(25, 60),
            FinalChaos = Random.Range(10, 70),
            ResolvedIncidents = Random.Range(2, 6),
            WasSuspended = false
        };

        GameManager.Instance.CurrentRunResult = fakeResult;

        Debug.Log("Run generated.");

        ScreenManager.Instance
        .OpenPerformance();
    }
}