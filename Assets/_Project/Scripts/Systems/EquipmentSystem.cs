using UnityEngine;

public class EquipmentSystem : MonoBehaviour
{
    public static EquipmentSystem Instance;

    public string EquippedHair;

    public string EquippedCoolStuff;

    public string EquippedShirt;

    public string EquippedCoat;

    public string EquippedTrousers;

    public string EquippedShoes;

    public string EquippedAura;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}