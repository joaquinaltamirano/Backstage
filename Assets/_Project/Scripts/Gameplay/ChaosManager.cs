using UnityEngine;

public class ChaosManager : MonoBehaviour
{
    public int CurrentChaos;

    public int MaxChaos = 100;

    public void AddChaos(int amount)
    {
        CurrentChaos += amount;

        if (CurrentChaos > MaxChaos)
        {
            CurrentChaos = MaxChaos;
        }
    }

    public void ReduceChaos(int amount)
    {
        CurrentChaos -= amount;

        if (CurrentChaos < 0)
        {
            CurrentChaos = 0;
        }
    }
}