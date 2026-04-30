using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int jornada = 1;
    public PlayerData player;
    public GameplayResult lastResult;
    public string currentEventName;
    public string currentEventType;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            player = new PlayerData(); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ApplyResult()
    {
        player.currentXP += lastResult.xpEarned;
        player.money += lastResult.moneyEarned;

        CheckLevelUp();
    }

    void CheckLevelUp()
    {
        while (player.currentXP >= player.maxXP)
        {
            player.currentXP -= player.maxXP;
            player.level++;

            Debug.Log("LEVEL UP → " + player.level);
        }
    }

    public void SetEvent(string eventName, string eventType)
    {
        currentEventName = eventName;
        currentEventType = eventType;
    }
}