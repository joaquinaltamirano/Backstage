using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class UnlockPopupController
    : MonoBehaviour
{
    private bool canClose;

    [Header("Background")]
    [SerializeField]
    private Button
        backgroundButton;

    [Header("Bubbles")]
    [SerializeField]
    private GameObject
        surprisedBubble;

    [SerializeField]
    private GameObject
        misteryBubble;

    [Header("Level")]
    [SerializeField]
    private TMP_Text
        levelText;

    [Header("Content Variants")]
    [SerializeField]
    private GameObject
        newBadge;

    [SerializeField]
    private GameObject
        newChat;

    [SerializeField]
    private GameObject
        newFeature;

    [SerializeField]
    private GameObject
        newScreen;

    [SerializeField]
    private GameObject
        newMistery;

    [Header("Badge")]
    [SerializeField]
    private Image
        badgeImage;

    [SerializeField]
    private TMP_Text
        badgeTitleText;

    [SerializeField]
    private TMP_Text
        coinRewardText;

    [SerializeField]
    private TMP_Text
        rpRewardText;

    [Header("Chat")]
    [SerializeField]
    private Image
        chatAvatarImage;

    [SerializeField]
    private TMP_Text
        chatCharacterNameText;

    [SerializeField]
    private TMP_Text
    chatUnlockText;

    [Header("Feature")]
    [SerializeField]
    private Image
        featureImage;

    [SerializeField]
    private TMP_Text
        featureNameText;

    [SerializeField]
    private TMP_Text
    featureUnlockText;

    [Header("Screen")]
    [SerializeField]
    private Image
        screenImage;

    [SerializeField]
    private TMP_Text
        screenNameText;

    [SerializeField]
    private TMP_Text
    screenUnlockText;

    [SerializeField]
    private Sprite
        shopSprite;

    [SerializeField]
    private Sprite
        roadieSprite;

    private void Awake()
    {
        gameObject
            .SetActive(false);
    }

    private void Start()
    {
        backgroundButton
            .onClick
            .AddListener(
                ClosePopup
            );
    }

    public void OpenPopup()
    {
        gameObject
            .SetActive(true);

        canClose =
            false;

        CancelInvoke();

        Invoke(
            nameof(
                EnableClose
            ),
            0.1f
        );

        RefreshContent();
    }

    public void ClosePopup()
    {
        if (!canClose)
            return;

        gameObject
            .SetActive(false);
    }

    private void RefreshContent()
    {
        HideAll();

        PlayerSaveData save =
            SaveManager
            .Instance
            .CurrentSave;

        int nextLevel =
            save.Level + 1;

        LevelRewardData level =
            ProgressionManager
            .Instance
            .GetLevelData(
                nextLevel
            );

        if (level == null)
        {
            ShowMystery(
                nextLevel
            );

            return;
        }

        levelText.text =
            "Nivel "
            + nextLevel;

        UnlockReward reward =
            level
            .rewards
            .FirstOrDefault(
                r =>
                r.showPopup
            );

        if (reward == null)
        {
            ShowMystery(
                nextLevel
            );

            return;
        }

        switch (
            reward.unlockType
        )
        {
            case UnlockType.Badge:

                ShowBadge(
                    reward
                );

                break;

            case UnlockType.Chat:

                ShowChat(
                    reward
                );

                break;

            case UnlockType.Feature:

                ShowFeature(
                    reward
                );

                break;

            case UnlockType.Screen:

                ShowScreen(
                    reward
                );

                break;

            case UnlockType.Mystery:

                ShowMystery(
                    nextLevel
                );

                break;
        }
    }

    private void HideAll()
    {
        surprisedBubble
            .SetActive(false);

        misteryBubble
            .SetActive(false);

        newBadge
            .SetActive(false);

        newChat
            .SetActive(false);

        newFeature
            .SetActive(false);

        newScreen
            .SetActive(false);

        newMistery
            .SetActive(false);

        featureNameText.text = "";

        screenNameText.text =
            "";

        chatCharacterNameText.text =
            "";

        featureUnlockText.text =
            "NUEVA FEATURE!";

        screenUnlockText.text =
            "NUEVA PANTALLA!";

        chatUnlockText.text =
            "NUEVO CHAT!";
    }

    private void ShowBadge(
        UnlockReward reward
    )
    {
        surprisedBubble
            .SetActive(true);

        newBadge
            .SetActive(true);

        BadgeData badge =
            ProgressionManager
            .Instance
            .GetBadge(
                reward.unlockId
            );

        if (badge == null)
            return;

        badgeImage.sprite =
            badge.badgeSprite;

        badgeTitleText.text =
            badge.badgeTitle;

        coinRewardText.text =
            "+"
            + badge.coinReward;

        rpRewardText.text =
            "+"
            + badge
            .roadiePointsReward;
    }

    private void ShowChat(
    UnlockReward reward
)
    {
        surprisedBubble
            .SetActive(true);

        newChat
            .SetActive(true);

        ChatDefinition
            chat =
            ChatService
            .Instance
            .GetDefinition(
                reward.unlockId
            );

        if (chat == null)
            return;

        chatCharacterNameText
            .text =
            chat.DisplayName;

        chatAvatarImage
            .sprite =
            ChatController
            .Instance
            .GetAvatar(
                chat.ChatType
            );

        chatUnlockText.text =
            "NUEVO CHAT!";
    }

    private void ShowFeature(
    UnlockReward reward
)
    {
        surprisedBubble
            .SetActive(true);

        newFeature
            .SetActive(true);

        FeatureDefinition
            feature =
            ProgressionManager
            .Instance
            .GetFeature(
                reward.unlockId
            );

        if (feature == null)
        {
            Debug.LogError(
                $"Feature not found: " +
                reward.unlockId
            );

            return;
        }

        featureNameText
            .text =
            feature.DisplayName;

        featureImage
            .sprite =
            feature.Icon;

        featureUnlockText.text =
            "NUEVO EQUIPO!";
    }

    private void ShowScreen(
    UnlockReward reward
)
    {
        surprisedBubble
            .SetActive(true);

        newScreen
            .SetActive(true);

        ScreenDefinition
            screen =
            ProgressionManager
            .Instance
            .GetScreen(
                reward.unlockId
            );

        if (screen == null)
            return;

        screenNameText.text =
            screen.DisplayName;

        screenImage.sprite =
            screen.Icon;

        screenUnlockText.text =
            "NUEVA PANTALLA!";
    }

    private void ShowMystery(
        int level
    )
    {
        misteryBubble
            .SetActive(true);

        newMistery
            .SetActive(true);

        levelText.text =
            "Nivel "
            + level;
    }

    private void EnableClose()
    {
        canClose =
            true;
    }
}