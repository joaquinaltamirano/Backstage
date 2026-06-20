using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PerformanceController : MonoBehaviour
{
    [Header("Reward Panel")]
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private TMP_Text chaosText;

    [Header("Player Panel")]
    [SerializeField] private GameObject levelIndicator;

    [SerializeField] private Image badgeImage;
    [SerializeField] private TMP_Text badgeTitleText;

    [SerializeField] private Image xpBarFill;
    [SerializeField] private TMP_Text currentXPText;

    [Header("Comments")]
    [SerializeField] private Transform commentsContent;
    [SerializeField] private CommentController commentPrefab;

    [Header("Buttons")]
    [SerializeField] private Button continueButton;

    [Header("Social Feed")]
    [SerializeField] private Sprite[] commentAvatars;

    private void Start()
    {
        continueButton.onClick.AddListener(OnContinue);
    }

    private void OnEnable()
    {
        if (levelIndicator != null)
        {
            levelIndicator.SetActive(false);
        }

        RefreshPerformance();
    }

    public void RefreshPerformance()
    {
        PerformanceResultData result = GameManager.Instance.CurrentRunResult;

        if (result == null)
        {
            Debug.LogWarning("No performance result found.");
            return;
        }

        RefreshPlayerPanel(result);
        RefreshRewards(result);
        RefreshComments(result);

        Debug.Log("Performance refreshed.");
    }

    private void RefreshPlayerPanel(
       PerformanceResultData result)
    {
        PlayerSaveData save =
            SaveManager.Instance.CurrentSave;

        ProgressionPreview preview =
            ProgressionManager.Instance
            .GetPreview(
                save.Level,
                save.XP,
                result.XPReward);

        if (levelIndicator != null)
        {
            levelIndicator.SetActive(
                preview.DidLevelUp);
        }

        BadgeData badge =
    preview.PreviewBadge;

        if (badge != null)
        {
            badgeTitleText.text =
                badge.badgeTitle;

            badgeImage.sprite =
                badge.badgeSprite;
        }

        if (preview.XPRequired > 0)
        {
            currentXPText.text =
                $"{preview.XP}/{preview.XPRequired}";

            xpBarFill.fillAmount =
                Mathf.Clamp01(
                    (float)preview.XP /
                    preview.XPRequired);
        }
        else
        {
            currentXPText.text =
                "MAX";

            xpBarFill.fillAmount =
                1f;
        }
    }

    private void RefreshRewards(PerformanceResultData result)
    {
        coinsText.text = $"+{result.CoinReward}";
        xpText.text = $"+{result.XPReward}";
        chaosText.text = $"{result.FinalChaos}%";
    }

    private void RefreshComments(PerformanceResultData result)
    {
        foreach (Transform child in commentsContent)
        {
            Destroy(child.gameObject);
        }

        List<CommentData> comments = PerformanceCommentGenerator.Generate(result, commentAvatars);

        foreach (CommentData comment in comments)
        {
            CommentController instance = Instantiate(commentPrefab, commentsContent);
            instance.Setup(comment);
        }
    }

    private void OnContinue()
    {
        Debug.Log("Processing progression...");
        ProgressionManager.Instance.ProcessRunRewards();

        Debug.Log("Returning to Suite...");
        ScreenManager.Instance.OpenSuite();
    }
}