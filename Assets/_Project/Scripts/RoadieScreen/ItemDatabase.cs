using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    menuName = "Backstage/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public List<ItemDefinition> Items;
}