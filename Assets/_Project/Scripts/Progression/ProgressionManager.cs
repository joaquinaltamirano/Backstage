using UnityEngine;
using System.Linq;

public class ProgressionManager
    : MonoBehaviour
{
    public static
        ProgressionManager
        Instance;

    private
        ProgressionDatabase
        database;

    private
        FeatureDatabase
        featureDatabase;

    private
        ScreenDatabase
        screenDatabase;

    private void Awake()
    {
        if (
            Instance == null
        )
        {
            Instance = this;

            DontDestroyOnLoad(
                gameObject
            );
        }
        else
        {
            Destroy(
                gameObject
            );

            return;
        }

        database =
            Resources.Load
            <ProgressionDatabase>(
                "Data/ProgressionDatabase"
            );

        featureDatabase =
            Resources.Load
            <FeatureDatabase>(
                "Data/FeatureDatabase"
            );

        screenDatabase =
            Resources.Load
            <ScreenDatabase>(
                "Data/ScreenDatabase"
            );
    }

    public void ProcessRunRewards()
    {
        PlayerSaveData save =
            SaveManager
            .Instance
            .CurrentSave;

        PerformanceResultData
            result =
            GameManager
            .Instance
            .CurrentRunResult;

        save.XP +=
            result.XPReward;

        save.Coins +=
            result.CoinReward;

        LevelRewardData
            nextLevel =
            GetLevelData(
                save.Level + 1
            );

        if (
            nextLevel != null
            &&
            save.XP >=
            nextLevel
            .xpRequired
        )
        {
            LevelUp(
                nextLevel
            );
        }

        SaveManager
            .Instance
            .SaveGame();
    }

    private void LevelUp(
        LevelRewardData
        reward
    )
    {
        PlayerSaveData
            save =
            SaveManager
            .Instance
            .CurrentSave;

        save.Level++;

        foreach (
            UnlockReward
            unlock
            in reward.rewards
        )
        {
            ProcessUnlock(
                unlock
            );
        }

        Debug.Log(
            $"LEVEL UP! " +
            $"New Level: " +
            save.Level
        );
    }

    private void ProcessUnlock(
        UnlockReward
        reward
    )
    {
        PlayerSaveData
            save =
            SaveManager
            .Instance
            .CurrentSave;

        switch (
            reward.unlockType
        )
        {
            case UnlockType.Badge:

                UnlockBadge(
                    reward.unlockId
                );

                break;

            case UnlockType.Chat:

                ChatService
                    .Instance
                    .UnlockChat(
                        reward.unlockId
                    );

                break;

            case UnlockType.Feature:

                UnlockFeature(
                    reward.unlockId
                );

                break;

            case UnlockType.Screen:

                UnlockScreen(
                    reward.unlockId
                );

                break;
        }
    }

    private void UnlockBadge(
        string badgeId
    )
    {
        PlayerSaveData
            save =
            SaveManager
            .Instance
            .CurrentSave;

        BadgeData badge =
            database
            .badges
            .FirstOrDefault(
                b =>
                b.badgeId
                == badgeId
            );

        if (
            badge == null
        )
        {
            Debug.LogError(
                $"Badge " +
                $"{badgeId} " +
                $"not found."
            );

            return;
        }

        save.CurrentBadgeId =
            badge.badgeId;

        if (
            !save
            .UnlockedBadges
            .Contains(
                badge.badgeId
            )
        )
        {
            save
                .UnlockedBadges
                .Add(
                    badge.badgeId
                );
        }

        save.Coins +=
            badge
            .coinReward;

        save.RoadiePoints +=
            badge
            .roadiePointsReward;

        // Red dot roadie
        if (
            save
            .UnlockedScreens
            .Contains(
                "roadie"
            )
        )
        {
            if (
                !save
                .PendingNotifications
                .Contains(
                    "roadie"
                )
            )
            {
                save
                    .PendingNotifications
                    .Add(
                        "roadie"
                    );
            }
        }

        Debug.Log(
            $"Unlocked Badge: " +
            badge.badgeTitle
        );
    }

    private void UnlockFeature(
        string featureId
    )
    {
        PlayerSaveData
            save =
            SaveManager
            .Instance
            .CurrentSave;

        if (
            !save
            .PendingNotifications
            .Contains(
                "shop"
            )
        )
        {
            save
                .PendingNotifications
                .Add(
                    "shop"
                );
        }

        Debug.Log(
            $"Feature unlocked: " +
            featureId
        );
    }

    private void UnlockScreen(
        string screenId
    )
    {
        PlayerSaveData
            save =
            SaveManager
            .Instance
            .CurrentSave;

        if (
            !save
            .UnlockedScreens
            .Contains(
                screenId
            )
        )
        {
            save
                .UnlockedScreens
                .Add(
                    screenId
                );
        }

        if (
            !save
            .PendingNotifications
            .Contains(
                screenId
            )
        )
        {
            save
                .PendingNotifications
                .Add(
                    screenId
                );
        }

        Debug.Log(
            $"Screen unlocked: " +
            screenId
        );
    }

    public LevelRewardData
        GetLevelData(
        int level
    )
    {
        return database
            .levelRewards
            .FirstOrDefault(
                l =>
                l.level
                == level
            );
    }

    public BadgeData
        GetCurrentBadge()
    {
        string badgeId =
            SaveManager
            .Instance
            .CurrentSave
            .CurrentBadgeId;

        return database
            .badges
            .FirstOrDefault(
                b =>
                b.badgeId
                == badgeId
            );
    }

    public BadgeData
        GetBadge(
        string badgeId
    )
    {
        return database
            .badges
            .FirstOrDefault(
                b =>
                b.badgeId
                == badgeId
            );
    }

    public FeatureDefinition
        GetFeature(
        string featureId
    )
    {
        return featureDatabase
            .Features
            .FirstOrDefault(
                f =>
                f.FeatureId
                == featureId
            );
    }

    public ScreenDefinition
        GetScreen(
        string screenId
    )
    {
        return screenDatabase
            .Screens
            .FirstOrDefault(
                s =>
                s.ScreenId
                == screenId
            );
    }
}