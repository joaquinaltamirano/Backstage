using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Screens")]
    public GameObject screenMainMenu;
    public GameObject screenSuite;
    public GameObject screenSimulation;
    public GameObject screenPerformance;
    public GameObject screenSettings;
    public GameObject screenGallery;

    [Header("Controllers")]
    public SuiteController suiteController;
    public PerformanceController performanceController;
    public SimulationController simulationController;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        ShowMainMenu();
    }

    // =========================
    // CORE
    // =========================

    void HideAll()
    {
        screenMainMenu.SetActive(false);
        screenSuite.SetActive(false);
        screenSimulation.SetActive(false);
        screenPerformance.SetActive(false);
        screenSettings.SetActive(false);
        screenGallery.SetActive(false);
    }

    // =========================
    // SCREENS
    // =========================

    public void ShowMainMenu()
    {
        HideAll();
        screenMainMenu.SetActive(true);
    }

    public void ShowSuite()
    {
        HideAll();
        screenSuite.SetActive(true);

        if (suiteController != null)
            suiteController.Refresh();
        else
            Debug.LogError("SuiteController NO asignado");
    }

    public void ShowSimulation()
    {
        HideAll();
        screenSimulation.SetActive(true);
    }

    public void ShowPerformance()
    {
        HideAll();
        screenPerformance.SetActive(true);

        if (performanceController != null)
            performanceController.LoadResult();
        else
            Debug.LogError("PerformanceController NO asignado");
    }

    public void ShowSettings()
    {
        HideAll();
        screenSettings.SetActive(true);
    }

    public void ShowGallery()
    {
        HideAll();
        screenGallery.SetActive(true);
    }
}