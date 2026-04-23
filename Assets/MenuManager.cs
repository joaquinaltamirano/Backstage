using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [Header("Pantalla que debe iniciar activa")]
    public GameObject screenMainMenu;

    [Header("Todas las demás pantallas (se apagarán al inicio)")]
    public GameObject[] otherScreens;

    // Awake se ejecuta antes que el primer frame del juego
    void Awake()
    {
        // 1. Apagamos todo lo que esté en la lista de 'otras pantallas'
        foreach (GameObject screen in otherScreens)
        {
            if (screen != null)
            {
                screen.SetActive(false);
            }
        }

        // 2. Nos aseguramos de que el Main Menu esté prendido
        if (screenMainMenu != null)
        {
            screenMainMenu.SetActive(true);
        }
    }
}