using UnityEngine;

public class EventSessionManager : MonoBehaviour
{
    public float RemainingEventTime;

    public bool IsEventRunning;

    private void Update()
    {
        if (!IsEventRunning)
        {
            return;
        }

        RemainingEventTime -= Time.deltaTime;

        if (RemainingEventTime <= 0)
        {
            EndSession();
        }
    }

    public void StartSession(float duration)
    {
        RemainingEventTime = duration;

        IsEventRunning = true;
    }

    public void EndSession()
    {
        IsEventRunning = false;

        GameplayManager.Instance.EndEvent();
    }
}