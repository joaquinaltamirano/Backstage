using UnityEngine;

public class PanicSystem : MonoBehaviour
{
    public void UsePanicButton(int chaosReduction)
    {
        ChaosManager chaosManager = FindObjectOfType<ChaosManager>();

        chaosManager.ReduceChaos(chaosReduction);

        Debug.Log("Panic button used");
    }
}