using System.Collections.Generic;

[System.Serializable]
public class ZoneData
{
    public ZoneType ZoneType;

    public List<MinigameType> AllowedMinigames;

    public bool CanSpawnIncidents;
}