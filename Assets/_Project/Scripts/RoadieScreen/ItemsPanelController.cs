using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class ItemsPanelController : MonoBehaviour
{
    [SerializeField]
    private ItemDatabase database;

    [SerializeField]
    private Transform contentParent;

    [SerializeField]
    private RoadieItemView itemPrefab;

    [SerializeField]
    private TMP_Text legText;

    private readonly List<RoadieItemView>
        spawnedItems =
            new();

    private int currentLeg = 1;

    private PlayerSaveData Save =>
        SaveManager.Instance.CurrentSave;

    private void OnEnable()
    {
        Refresh();
    }

    public void NextLeg()
    {
        currentLeg++;

        if (currentLeg > 7)
        {
            currentLeg = 1;
        }

        Refresh();
    }

    public void PreviousLeg()
    {
        currentLeg--;

        if (currentLeg < 1)
        {
            currentLeg = 7;
        }

        Refresh();
    }

    private void Refresh()
    {
        ClearItems();

        legText.text =
            $"LEG {currentLeg}";

        List<ItemDefinition> items =
            database.Items
            .Where(i => i.Leg == currentLeg)
            .ToList();

        foreach (ItemDefinition item in items)
        {
            bool unlocked =
                Save.UnlockedItems
                .Contains(item.Id);

            RoadieItemView view =
                Instantiate(
                    itemPrefab,
                    contentParent);

            view.SetData(
            item.Icon, 
            item.Mission
        );

            spawnedItems.Add(view);
        }
    }

    private void ClearItems()
    {
        foreach (var item in spawnedItems)
        {
            if (item != null)
            {
                Destroy(item.gameObject);
            }
        }

        spawnedItems.Clear();
    }
}