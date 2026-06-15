using UnityEngine;

[System.Serializable]
public class FeatureDefinition
{
    public string FeatureId;

    public string DisplayName;

    [TextArea]
    public string Description;

    public Sprite Icon;

    [Header("Notifications")]
    public string NotificationTarget;
}