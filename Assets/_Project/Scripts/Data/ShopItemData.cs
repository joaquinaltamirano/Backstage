using UnityEngine;

[CreateAssetMenu(fileName = "ShopItem", menuName = "Backstage/Shop Item")]
public class ShopItemData : ScriptableObject
{
    public string ItemId;

    public string ItemName;

    public ShopCategory Category;

    public int Price;

    public bool IsPremium;
}