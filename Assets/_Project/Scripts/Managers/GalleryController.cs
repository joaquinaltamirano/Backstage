using TMPro;
using UnityEngine;

public class GalleryController : MonoBehaviour
{
    [Header("Header")]
    [SerializeField] private TMP_Text legTitle;

    [Header("Sections")]
    [SerializeField] private Transform badgeSection;
    [SerializeField] private Transform itemSection;
    [SerializeField] private Transform specialSection;

    [Header("Prefabs")]
    [SerializeField] private GameObject badgePrefab;
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private GameObject specialPrefab;

    private int currentLegIndex = 0;

    private readonly string[] legNames =
    {
        "The Local Crew",
        "On the Road",
        "Fuel & Fatigue",
        "Neon Access",
        "R.I.P (Rock In Progress)",
        "Golden Era",
        "Status"
    };

    private void Start()
    {
        RefreshGallery();
    }

    public void NextLeg()
    {
        currentLegIndex++;

        if (currentLegIndex >= legNames.Length)
            currentLegIndex = 0;

        RefreshGallery();
    }

    public void PreviousLeg()
    {
        currentLegIndex--;

        if (currentLegIndex < 0)
            currentLegIndex = legNames.Length - 1;

        RefreshGallery();
    }

    private void RefreshGallery()
    {
        ClearSections();

        legTitle.text = legNames[currentLegIndex];

        ConfigureCurrentLeg();
    }

    private void ConfigureCurrentLeg()
    {
        int badgeCount = 3;
        int itemCount = 6;
        int specialCount = 2;

        if (currentLegIndex == 0)
        {
            itemCount = 4;
        }

        if (currentLegIndex == 2 || currentLegIndex == 4)
        {
            itemCount = 5;
        } 
        // Última leg
        if (currentLegIndex == 6)
        {
            badgeCount = 2;
            itemCount = 7;
        }

        SpawnPrefabs(
            badgePrefab,
            badgeSection,
            badgeCount
        );

        SpawnPrefabs(
            itemPrefab,
            itemSection,
            itemCount
        );

        SpawnPrefabs(
            specialPrefab,
            specialSection,
            specialCount
        );
    }

    private void SpawnPrefabs(
        GameObject prefab,
        Transform parent,
        int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Instantiate(prefab, parent);
        }
    }

    private void ClearSections()
    {
        ClearContainer(badgeSection);
        ClearContainer(itemSection);
        ClearContainer(specialSection);
    }

    private void ClearContainer(Transform container)
    {
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
    }
}
