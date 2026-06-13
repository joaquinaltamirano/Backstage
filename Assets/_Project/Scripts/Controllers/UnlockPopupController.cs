using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class UnlockPopupController : MonoBehaviour
{
    private bool canClose;

    [Header("Bubbles")]
    [SerializeField] private GameObject surprisedBubble;
    [SerializeField] private GameObject misteryBubble;

    [Header("Level")]
    [SerializeField] private TMP_Text levelText;

    [Header("Content Variants")]
    [SerializeField] private GameObject newBadge;
    [SerializeField] private GameObject newChat;
    [SerializeField] private GameObject newFeature;
    [SerializeField] private GameObject newScreen;
    [SerializeField] private GameObject newMistery;

    [Header("Badge")]
    [SerializeField] private Image badgeImage;
    [SerializeField] private TMP_Text badgeTitleText;
    [SerializeField] private TMP_Text coinRewardText;
    [SerializeField] private TMP_Text rpRewardText;

    [Header("Chat")]
    [SerializeField] private TMP_Text chatCharacterNameText;

    [Header("Feature")]
    [SerializeField] private Image featureImage;
    [SerializeField] private TMP_Text featureNameText;

    [Header("Screen")]
    [SerializeField]
    private Image screenImage;

    [SerializeField]
    private TMP_Text screenNameText;

    [SerializeField]
    private Sprite shopSprite;

    [SerializeField]
    private Sprite roadieSprite;

    private Button backgroundButton;

    private void Start()
    {
        ClosePopup();
        Button rootButton =
    GetComponent<Button>();

        rootButton.onClick
            .AddListener(ClosePopup);
    }

    public void OpenPopup()
    {
        gameObject.SetActive(true);

        canClose = false;

        Invoke(
            nameof(EnableClose),
            0.1f
        );

        RefreshContent();
    }

    public void ClosePopup()
    {
        if (!canClose)
            return;

        gameObject.SetActive(false);
    }

    private void RefreshContent()
    {
        HideAll();

        PlayerSaveData save =
            SaveManager.Instance.CurrentSave;

        int nextLevel =
            save.Level + 1;

        LevelRewardData reward =
            ProgressionManager.Instance
            .GetLevelData(nextLevel);

        if (reward == null)
        {
            ShowMystery(nextLevel);
            return;
        }

        levelText.text =
            "Nivel " + nextLevel;

        switch (reward.unlockType)
        {
            case UnlockType.Badge:
                ShowBadge(reward);
                break;

            case UnlockType.Chat:
                ShowChat(reward);
                break;

            case UnlockType.Feature:
                ShowFeature(reward);
                break;

            case UnlockType.Screen:
                ShowScreen(reward);
                break;

            case UnlockType.Mystery:
                ShowMystery(nextLevel);
                break;
        }
    }

    private void HideAll()
    {
        surprisedBubble.SetActive(false);
        misteryBubble.SetActive(false);

        newBadge.SetActive(false);
        newChat.SetActive(false);
        newFeature.SetActive(false);
        newScreen.SetActive(false);
        newMistery.SetActive(false);
    }

    private void ShowBadge(
        LevelRewardData reward
    )
    {
        surprisedBubble.SetActive(true);
        newBadge.SetActive(true);

        BadgeData badge =
            ProgressionManager.Instance
            .GetBadge(reward.unlockId);

        if (badge == null)
            return;

        badgeImage.sprite =
            badge.badgeSprite;

        badgeTitleText.text =
            badge.badgeTitle;

        coinRewardText.text =
            "+" + badge.coinReward;

        rpRewardText.text =
            "+" + badge.roadiePointsReward;
    }

    private void ShowChat(
        LevelRewardData reward
    )
    {
        surprisedBubble.SetActive(true);
        newChat.SetActive(true);

        chatCharacterNameText.text =
            reward.unlockId;
    }

    private void ShowFeature(
        LevelRewardData reward
    )
    {
        surprisedBubble.SetActive(true);
        newFeature.SetActive(true);

        featureNameText.text =
            reward.unlockId;
    }

    private void ShowScreen(
    LevelRewardData reward
)
    {
        surprisedBubble.SetActive(true);

        newScreen.SetActive(true);

        switch (reward.unlockId)
        {
            case "shop":

                screenImage.sprite =
                    shopSprite;

                screenNameText.text =
                    "TIENDA";

                break;

            case "roadie":

                screenImage.sprite =
                    roadieSprite;

                screenNameText.text =
                    "ROADIE";

                break;
        }
    }

    private void ShowMystery(
        int level
    )
    {
        misteryBubble.SetActive(true);
        newMistery.SetActive(true);

        levelText.text =
            "Nivel " + level;
    }

    private void EnableClose()
    {
        canClose = true;
    }
}
