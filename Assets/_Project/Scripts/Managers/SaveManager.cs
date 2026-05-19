using UnityEngine;
using System.IO;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public PlayerSaveData CurrentSave;

    private string savePath;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            savePath = Application.persistentDataPath + "/save.json";

            LoadGame();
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

            Debug.Log("Save Loaded");
        }
        else
        {
            CreateNewSave();
        }
    }

    public void CreateNewSave()
    {
        CurrentSave = new PlayerSaveData();

        SaveGame();

        Debug.Log("New Save Created");
    }
}