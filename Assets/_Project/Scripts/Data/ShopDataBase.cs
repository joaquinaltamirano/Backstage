using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShopDatabase", menuName = "Backstage/Shop Database")]
public class ShopDatabase : ScriptableObject
{
    public List<ShopItemData> Items;
}
