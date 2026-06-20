using UnityEngine;
using System.IO;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public PlayerSaveData CurrentSave;

    private string savePath;

    [SerializeField]
    private bool resetSaveOnPlay;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            savePath =
    Application.persistentDataPath
    + "/save.json";

            if (resetSaveOnPlay)
            {
                DeleteSave();
            }
            else
            {
                LoadGame();
            }
            ChatService.Instance?.Initialize();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveGame()
    {
        string json = JsonUtility.ToJson(CurrentSave, true);

        File.WriteAllText(savePath, json);

        Debug.Log("Game Saved");
    }

    public void LoadGame()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);

            CurrentSave = JsonUtility.FromJson<PlayerSaveData>(json);

            ApplyDefaultValues();

            Debug.Log("Save Loaded");
        }
        else
        {
            CreateNewSave();
        }
    }

    private void ApplyDefaultValues()
    {
        if (CurrentSave == null)
        {
            CurrentSave = new PlayerSaveData();
            return;
        }

        // Fix saves viejos
        if (string.IsNullOrEmpty(CurrentSave.CurrentBadgeId))
        {
            CurrentSave.CurrentBadgeId = "badge_0";
        }

        if (CurrentSave.UnlockedBadges == null)
        {
            CurrentSave.UnlockedBadges = new();
        }

        if (CurrentSave.UnlockedChats == null)
        {
            CurrentSave.UnlockedChats = new();
        }

        if (
    CurrentSave
    .CompletedConversations
    == null
)
        {
            CurrentSave
                .CompletedConversations =
                    new();
        }

        if (
            CurrentSave
            .ActiveConversations
            == null
        )
        {
            CurrentSave
                .ActiveConversations =
                    new();
        }

        if (
            CurrentSave
            .UnreadChats
            == null
        )
        {
            CurrentSave
                .UnreadChats =
                    new();
        }

        if (CurrentSave.Skills == null)
        {
            CurrentSave.Skills = new();
        }

        if (CurrentSave.Stats == null)
        {
            CurrentSave.Stats =
                new PlayerStatsData();
        }

        if (CurrentSave.UnlockedItems == null)
        {
            CurrentSave.UnlockedItems = new();
        }

        if (CurrentSave.UnlockedScreens == null)
        {
            CurrentSave.UnlockedScreens = new();
        }

        if (CurrentSave.PendingNotifications == null)
        {
            CurrentSave.PendingNotifications = new();
        }

        if (CurrentSave.OwnedCosmetics == null)
        {
            CurrentSave.OwnedCosmetics = new();
        }

        if (CurrentSave.Flags == null)
        {
            CurrentSave.Flags = new PlayerFlags();
        }
    }

    public void CreateNewSave()
    {
        CurrentSave = new PlayerSaveData();

        SaveGame();

        Debug.Log("New Save Created");
    }

    // Quality of life
    public void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
        }

        CreateNewSave();

        Debug.Log("Save Deleted");
    }
}