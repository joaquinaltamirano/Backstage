using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ScreenDatabase",
    menuName =
    "Backstage/Screen Database"
)]
public class ScreenDatabase
    : ScriptableObject
{
    public List<ScreenDefinition>
        Screens =
            new();
}