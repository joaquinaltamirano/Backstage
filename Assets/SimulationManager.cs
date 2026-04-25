using UnityEngine;

public class SimulationManager : MonoBehaviour
{
    public GameplaySimulator simulator;

    public void FinishGame()
    {
        var result = simulator.Simulate();

        GameManager.Instance.lastResult = result;

        UIManager.Instance.ShowPerformance();
    }
}