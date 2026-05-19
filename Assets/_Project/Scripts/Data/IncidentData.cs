[System.Serializable]
public class IncidentData
{
    public string IncidentId;

    public string IncidentName;

    public IncidentSeverity Severity;

    public MinigameType MinigameType;

    public int ChaosGenerated;

    public int ChaosReducedOnFix;

    public int TimeBeforeEscalation;
}