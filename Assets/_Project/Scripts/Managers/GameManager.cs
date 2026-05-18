using UnityEngine;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerData player;
    public GameplayResult lastResult;
    public int jornada = 1;

    void Awake()
    {
        Instance = this;

        if (player == null)
        {
            player = new PlayerData();
            player.money = 100;
            player.currentXP = 0;
            player.level = 1;
        }
    }

    public void ApplyResult()
    {
        player.money += lastResult.moneyEarned;
        player.currentXP += lastResult.xpEarned;

        while (player.currentXP >= 100)
        {
            player.currentXP -= 100;
            player.level++;
        }

        jornada++;
    }

    public void SetEvent(string name, string type)
    {
        Debug.Log("Evento elegido: " + name);
    }
}