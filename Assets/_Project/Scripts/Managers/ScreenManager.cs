using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    public static ScreenManager Instance;

    public enum ScreenType
    {
        MainMenu,
        Gallery,
        Settings,
        Suite,
        Roadie,
        Simulation,
        Performance
    }

    [Header("Pantalla Inicial")]
    [SerializeField]
    private ScreenType pantallaInicial =
        ScreenType.MainMenu;

    [Header("Screens")]
    [SerializeField]
    private GameObject screenMainMenu;

    [SerializeField]
    private GameObject screenGallery;

    [SerializeField]
    private GameObject screenSettings;

    [SerializeField]
    private GameObject screenSuite;

    [SerializeField]
    private GameObject screenSimulation;

    [SerializeField]
    private GameObject screenPerformance;

    [SerializeField]
    private GameObject screenRoadie;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        ConfigureInitialScreen();
    }

    private void ConfigureInitialScreen()
    {
        OpenScreen(pantallaInicial);
    }

    public void OpenScreen(
        ScreenType screen
    )
    {
        HideAll();

        switch (screen)
        {
            case ScreenType.MainMenu:
                screenMainMenu.SetActive(true);
                break;

            case ScreenType.Gallery:
                screenGallery.SetActive(true);
                break;

            case ScreenType.Settings:
                screenSettings.SetActive(true);
                break;

            case ScreenType.Suite:
                screenSuite.SetActive(true);
                break;

            case ScreenType.Simulation:
                screenSimulation.SetActive(true);
                break;

            case ScreenType.Performance:
                screenPerformance.SetActive(true);
                break;

            case ScreenType.Roadie:
                screenRoadie.SetActive(true);
                break;
        }
    }

    public void OpenMainMenu()
    {
        OpenScreen(ScreenType.MainMenu);
    }

    public void OpenGallery()
    {
        OpenScreen(ScreenType.Gallery);
    }

    public void OpenSettings()
    {
        OpenScreen(ScreenType.Settings);
    }

    public void OpenSuite()
    {
        OpenScreen(ScreenType.Suite);
    }

    public void OpenSimulation()
    {
        OpenScreen(ScreenType.Simulation);
    }

    public void OpenPerformance()
    {
        OpenScreen(ScreenType.Performance);
    }

    public void OpenRoadie()
    {
        OpenScreen(ScreenType.Roadie);
    }

    private void HideAll()
    {
        if (screenMainMenu != null)
            screenMainMenu.SetActive(false);

        if (screenGallery != null)
            screenGallery.SetActive(false);

        if (screenSettings != null)
            screenSettings.SetActive(false);

        if (screenSuite != null)
            screenSuite.SetActive(false);

        if (screenSimulation != null)
            screenSimulation.SetActive(false);

        if (screenPerformance != null)
            screenPerformance.SetActive(false);

        if (screenRoadie != null)
            screenRoadie.SetActive(false);
    }

    public void ExitGame()
    {
        Debug.Log(
            "Closing Game..."
        );

        Application.Quit();
    }
}