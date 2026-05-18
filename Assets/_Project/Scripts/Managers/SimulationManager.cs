using UnityEngine;

public class SimulationController : MonoBehaviour
{
    public void StartSimulation()
    {
        var sim = new GameplaySimulator();

        GameManager.Instance.lastResult = sim.Simulate();

        UIManager.Instance.ShowPerformance();
    }
}