using UnityEngine;

[System.Serializable]
public class EventData
{
    public string EventName;

    public int DurationMinutes;

    public int CoinReward;

    public EventDifficulty Difficulty;
}

public enum EventDifficulty
{
    Easy,
    Medium,
    Hard
}