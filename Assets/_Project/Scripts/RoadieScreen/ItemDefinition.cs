using UnityEngine;

[CreateAssetMenu(
    menuName = "Backstage/Item Definition")]
public class ItemDefinition : ScriptableObject
{
    public string Id;

    public string ItemName;

    [TextArea]
    public string Mission;

    [Range(1, 7)]
    public int Leg;

    public Sprite Icon;
}