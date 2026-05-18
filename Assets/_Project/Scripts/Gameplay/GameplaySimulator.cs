using UnityEngine;

public class GameplaySimulator : MonoBehaviour
{
    public GameplayResult Simulate()
    {
        GameplayResult result = new GameplayResult();

        result.xpEarned = Random.Range(10, 50);
        result.moneyEarned = Random.Range(50, 150);
        result.chaos = Random.Range(0, 100);

        return result;
    }
}