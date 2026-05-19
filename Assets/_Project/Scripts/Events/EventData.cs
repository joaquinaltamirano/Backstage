using System.Collections.Generic;

[System.Serializable]
public class EventData
{
    public string EventId;

    public string EventName;

    public EventType EventType;

    public int Difficulty;

    public int DurationSeconds;

    public int MinIncidentRate;

    public int MaxIncidentRate;

    public List<ZoneType> Zones;
}