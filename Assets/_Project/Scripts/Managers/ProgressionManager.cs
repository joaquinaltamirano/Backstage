using UnityEngine;

public class ProgressionManager : MonoBehaviour
{
    public static ProgressionManager Instance;

    public ProgressionDatabase Database;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddXP(int amount)
    {
        SaveManager.Instance.CurrentSave.XP += amount;

        CheckLevelUp();

        SaveManager.Instance.SaveGame();
    }

    private void CheckLevelUp()
    {
        foreach (LevelRewardData levelData in Database.Levels)
        {
            if (SaveManager.Instance.CurrentSave.XP >= levelData.XPRequired &&
                SaveManager.Instance.CurrentSave.Level < levelData.Level)
            {
                LevelUp(levelData);
            }
        }
    }

    private void LevelUp(LevelRewardData levelData)
    {
        SaveManager.Instance.CurrentSave.Level = levelData.Level;

        ProcessReward(levelData);

        Debug.Log("Level Up: " + levelData.Level);
    }

    private void ProcessReward(LevelRewardData levelData)
    {
        switch (levelData.RewardType)
        {
            case RewardType.Badge:
                SaveManager.Instance.CurrentSave.UnlockedBadges.Add(levelData.RewardId);
                break;

            case RewardType.ChatUnlock:
                SaveManager.Instance.CurrentSave.UnlockedChats.Add(levelData.RewardId);
                break;

            case RewardType.Coins:
                SaveManager.Instance.CurrentSave.Coins += int.Parse(levelData.RewardId);
                break;
        }
    }


}