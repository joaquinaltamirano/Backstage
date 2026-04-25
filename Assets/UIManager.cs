using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject mainMenu;
    public GameObject suite;
    public GameObject simulation;
    public GameObject performance;

    public PerformanceController performanceController;

    void Awake()
    {
        Instance = this;
        // Forzamos el ocultado de todo ni bien nace el objeto
        HideAll();
    }

    void Start()
    {
        // Una vez que todo el juego cargó, mostramos el menú principal
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        HideAll();
        mainMenu.SetActive(true);
    }

    void HideAll()
    {
        mainMenu.SetActive(false);
        suite.SetActive(false);
        simulation.SetActive(false);
        performance.SetActive(false);
    }

    public void ShowSuite()
    {
        HideAll();
        suite.SetActive(true);
    }

    public void ShowSimulation()
    {
        HideAll();
        simulation.SetActive(true);
    }

    public void ShowPerformance()
    {
        HideAll();
        performance.SetActive(true);

        performanceController.LoadResult();
    }
}