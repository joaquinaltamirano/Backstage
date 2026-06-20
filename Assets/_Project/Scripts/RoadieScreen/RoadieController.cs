using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoadieController : MonoBehaviour
{
    public enum RoadieTab
    {
        Skills,
        Items,
        Stats
    }

    [Header("Buttons")]
    [SerializeField] private Button skillsButton;
    [SerializeField] private Button itemsButton;
    [SerializeField] private Button statsButton;

    [Header("Sprites")]
    [SerializeField] private Sprite selectedSprite;
    [SerializeField] private Sprite normalSprite;

    [Header("Panels")]
    [SerializeField] private GameObject skillsPanel;
    [SerializeField] private GameObject itemsPanel;
    [SerializeField] private GameObject statsPanel;

    [Header("UI")]
    [SerializeField] private TMP_Text titleText;

    private RoadieTab currentTab;

    private void Start()
    {
        skillsButton.onClick.AddListener(
            () => SetTab(RoadieTab.Skills));

        itemsButton.onClick.AddListener(
            () => SetTab(RoadieTab.Items));

        statsButton.onClick.AddListener(
            () => SetTab(RoadieTab.Stats));

        SetTab(RoadieTab.Skills);
    }

    public void SetTab(RoadieTab tab)
    {
        currentTab = tab;

        skillsPanel.SetActive(
            tab == RoadieTab.Skills);

        itemsPanel.SetActive(
            tab == RoadieTab.Items);

        statsPanel.SetActive(
            tab == RoadieTab.Stats);

        skillsButton.GetComponent<Image>().sprite =
            tab == RoadieTab.Skills
            ? selectedSprite
            : normalSprite;

        itemsButton.GetComponent<Image>().sprite =
            tab == RoadieTab.Items
            ? selectedSprite
            : normalSprite;

        statsButton.GetComponent<Image>().sprite =
            tab == RoadieTab.Stats
            ? selectedSprite
            : normalSprite;

        switch (tab)
        {
            case RoadieTab.Skills:
                titleText.text = "SKILLS";
                break;

            case RoadieTab.Items:
                titleText.text = "ITEMS";
                break;

            case RoadieTab.Stats:
                titleText.text = "STATS";
                break;
        }
    }

    public void BackToSuite()
    {
        ScreenManager.Instance.OpenSuite();
    }
}