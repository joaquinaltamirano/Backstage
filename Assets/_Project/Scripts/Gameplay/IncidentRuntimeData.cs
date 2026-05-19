[System.Serializable]
public class IncidentRuntimeData
{
    public IncidentData BaseData;

    public ZoneType CurrentZone;

    public bool IsResolved;

    public bool IsDelegated;

    public float RemainingTime;
}