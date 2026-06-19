using System.Collections.Generic;

[System.Serializable]
public class PerformanceResultData
{
    public int XPReward;
    public int CoinReward;

    public int FinalChaos;

    public bool WasSuspended;

    public int TotalIncidents;

    public int ResolvedIncidents;

    public int FailedIncidents;

    public int FailedMinigames;

    public List<ZonePerformanceData> Zones =
        new();
}