using System.Collections.Generic;
using UnityEngine;

public class StatsPanelController : MonoBehaviour
{
    [SerializeField]
    private Transform contentParent;

    [SerializeField]
    private StatView statPrefab;

    private readonly List<StatView>
        spawnedViews =
            new();

    private PlayerSaveData Save =>
        SaveManager.Instance.CurrentSave;

    private void OnEnable()
    {
        Refresh();
    }

    private void Refresh()
    {
        ClearViews();

        AddStat(
            "EVENTS COMPLETED",
            Save.Stats.EventsCompleted);

        AddStat(
            "EVENTS SUSPENDED",
            Save.Stats.EventsSuspended);

        AddStat(
            "INCIDENTS RESOLVED",
            Save.Stats.IncidentsResolved);

        AddStat(
            "INCIDENTS FAILED",
            Save.Stats.IncidentsFailed);

        AddStat(
            "COINS EARNED",
            Save.Stats.CoinsEarned);

        AddStat(
            "COINS SPENT",
            Save.Stats.CoinsSpent);
    }

    private void AddStat(
        string label,
        int value)
    {
        StatView view =
            Instantiate(
                statPrefab,
                contentParent);

        view.SetData(
            label,
            value.ToString());

        spawnedViews.Add(view);
    }

    private void ClearViews()
    {
        foreach (var view in spawnedViews)
        {
            if (view != null)
            {
                Destroy(view.gameObject);
            }
        }

        spawnedViews.Clear();
    }
}