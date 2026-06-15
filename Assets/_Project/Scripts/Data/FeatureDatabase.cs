using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "FeatureDatabase",
    menuName =
    "Backstage/Feature Database"
)]
public class FeatureDatabase
    : ScriptableObject
{
    public List<FeatureDefinition>
        Features =
            new();
}