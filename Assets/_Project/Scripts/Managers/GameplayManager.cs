using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    public static GameplayManager Instance;

    public GameplaySessionData CurrentSession;

    public EventData CurrentEvent;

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

    public void StartEvent(EventData eventData)
    {
        CurrentEvent = eventData;

        CurrentSession = new GameplaySessionData();

        Debug.Log("Started Event: " + eventData.EventName);
    }

    public void EndEvent()
    {
        Debug.Log("Event Ended");
    }
}