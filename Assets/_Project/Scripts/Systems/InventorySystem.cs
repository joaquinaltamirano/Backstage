using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance;

    public List<string> OwnedItems = new List<string>();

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

    public bool HasItem(string itemId)
    {
        return OwnedItems.Contains(itemId);
    }

    public void AddItem(string itemId)
    {
        if (!OwnedItems.Contains(itemId))
        {
            OwnedItems.Add(itemId);
        }
    }
}