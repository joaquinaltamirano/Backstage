using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SuiteController : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private Button backButton;
    [SerializeField] private Button moneyButton;
    [SerializeField] private Button roadieButton;
    [SerializeField] private Button shopButton;

    [Header("XP Panel")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text badgeTitleText;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private Image xpBar;
    [SerializeField] private Image badgeImage;
    [SerializeField] private Button infoButton;

    [Header("Chat")]
    [SerializeField] private Transform chatContent;

    private void Start()
    {
        RefreshSuite();
    }

    private void OnEnable()
    {
        RefreshSuite();
    }

    public void RefreshSuite()
    {
        PlayerSaveData save =
            SaveManager.Instance.CurrentSave;

        BadgeData currentBadge =
            ProgressionManager.Instance
            .GetCurrentBadge();

        if (currentBadge != null)
        {
            badgeTitleText.text =
                currentBadge.badgeTitle;

            badgeImage.sprite =
                currentBadge.badgeSprite;
        }

        levelText.text =
            "Nivel " + save.Level;

        LevelRewardData nextLevel =
            ProgressionManager.Instance
            .GetLevelData(save.Level + 1);

        if (nextLevel != null)
        {
            xpText.text =
                save.XP +
                "/" +
                nextLevel.xpRequired;

            float fillAmount =
                (float)save.XP /
                nextLevel.xpRequired;

            xpBar.fillAmount =
                fillAmount;
        }
        else
        {
            xpText.text =
                "MAX";

            xpBar.fillAmount = 1f;
        }

        Debug.Log(
            "Suite refreshed."
        );
    }
}