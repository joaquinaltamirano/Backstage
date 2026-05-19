using UnityEngine;

public class ScreenFlowManager : MonoBehaviour
{
    public static ScreenFlowManager Instance;

    public GameState CurrentScreen;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ChangeScreen(GameState newScreen)
    {
        CurrentScreen = newScreen;

        Debug.Log("Changed screen to: " + newScreen);
    }
}