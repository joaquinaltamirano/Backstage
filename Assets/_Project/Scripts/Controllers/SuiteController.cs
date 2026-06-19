using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SuiteController : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private Button backButton;
    [SerializeField] private Button moneyButton;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private Button roadieButton;
    [SerializeField] private Button shopButton;

    [Header("XP Panel")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text badgeTitleText;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private Image xpBar;
    [SerializeField] private Image badgeImage;
    [SerializeField] private Button infoButton;

    [SerializeField] private GameObject redDotShop;

    [SerializeField] private GameObject redDotRoadie;

    [Header("Chat")]
    [SerializeField] private Transform chatContent;

    [SerializeField]
    private UnlockPopupController unlockPopup;
    [SerializeField]
    private MoneyPopupController moneyPopup;

    private void Start()
    {
        RefreshSuite();

        shopButton.onClick
    .AddListener(OnShopClicked);

        roadieButton.onClick
            .AddListener(OnRoadieClicked);

        infoButton.onClick
    .AddListener(
        unlockPopup.OpenPopup
    );

        moneyButton.onClick
    .AddListener(
        moneyPopup.OpenPopup
    );
    }

    private void OnEnable()
    {
        ChatController
            .Instance
            ?.RefreshChats();

        RefreshSuite();
    }

    public void RefreshSuite()
    {
        PlayerSaveData save =
            SaveManager.Instance.CurrentSave;

        moneyText.text =
    save.Coins.ToString();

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

        RefreshButtons();
        RefreshNotifications();

        Debug.Log(
            "Suite refreshed."
        );
    }

    private void RefreshNotifications()
    {
        PlayerSaveData save =
            SaveManager.Instance.CurrentSave;

        bool showShopDot =
            save.PendingNotifications
            .Contains("shop");

        bool showRoadieDot =
            save.PendingNotifications
            .Contains("roadie");

        redDotShop.SetActive(
            showShopDot
        );

        redDotRoadie.SetActive(
            showRoadieDot
        );
    }

    private void OnShopClicked()
    {
        RemoveNotification("shop");
    }

    private void OnRoadieClicked()
    {
        RemoveNotification("roadie");
    }

    private void RemoveNotification(
        string notificationId
    )
    {
        PlayerSaveData save =
            SaveManager.Instance.CurrentSave;

        if (save.PendingNotifications
            .Contains(notificationId))
        {
            save.PendingNotifications
                .Remove(notificationId);

            SaveManager.Instance
                .SaveGame();

            RefreshNotifications();
        }
    }

    private void RefreshButtons()
    {
        PlayerSaveData save =
            SaveManager.Instance.CurrentSave;

        bool shopUnlocked =
            save.UnlockedScreens
            .Contains("shop");

        bool roadieUnlocked =
            save.UnlockedScreens
            .Contains("roadie");

        shopButton.interactable =
            shopUnlocked;

        roadieButton.interactable =
            roadieUnlocked;
    }
}