using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerData player;
    public GameplayResult lastResult;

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
    }
}