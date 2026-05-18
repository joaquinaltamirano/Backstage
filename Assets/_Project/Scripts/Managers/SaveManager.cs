using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public PlayerSaveData CurrentSave;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}