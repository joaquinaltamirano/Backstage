using UnityEngine;

public class ScreenManager : MonoBehaviour
{
   
    public enum ScreenType
    {
        MainMenu,
        Gallery,
        Settings,
        Suite,
        Simulation,
        Performance
    }

    [Header("Configuración Inicial")]
    [SerializeField] private ScreenType pantallaInicial = ScreenType.Suite;

    [Header("Referencias a las Pantallas")]
    [SerializeField] private GameObject screenMainMenu;
    [SerializeField] private GameObject screenGallery;
    [SerializeField] private GameObject screenSettings;
    [SerializeField] private GameObject screenSuite;
    [SerializeField] private GameObject screenSimulation;
    [SerializeField] private GameObject screenPerformance;

    private void Awake()
    {
        ConfigurarPantallaInicial();
    }

    private void ConfigurarPantallaInicial()
    {
        
        if (screenMainMenu != null) screenMainMenu.SetActive(false);
        if (screenGallery != null) screenGallery.SetActive(false);
        if (screenSettings != null) screenSettings.SetActive(false);
        if (screenSuite != null) screenSuite.SetActive(false);
        if (screenSimulation != null) screenSimulation.SetActive(false);
        if (screenPerformance != null) screenPerformance.SetActive(false);

        
        switch (pantallaInicial)
        {
            case ScreenType.MainMenu:
                if (screenMainMenu != null) screenMainMenu.SetActive(true);
                break;
            case ScreenType.Gallery:
                if (screenGallery != null) screenGallery.SetActive(true);
                break;
            case ScreenType.Settings:
                if (screenSettings != null) screenSettings.SetActive(true);
                break;
            case ScreenType.Suite:
                if (screenSuite != null) screenSuite.SetActive(true);
                break;
            case ScreenType.Simulation:
                if (screenSimulation != null) screenSimulation.SetActive(true);
                break;
            case ScreenType.Performance:
                if (screenPerformance != null) screenPerformance.SetActive(true);
                break;
        }
    }
}