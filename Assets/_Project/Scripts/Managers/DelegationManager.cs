using UnityEngine;

public class DelegationManager : MonoBehaviour
{
    public void DelegateIncident(IncidentRuntimeData incident)
    {
        incident.IsDelegated = true;

        Debug.Log("Incident delegated");
    }
}