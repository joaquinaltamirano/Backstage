using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ProgressionDatabase", menuName = "Backstage/Progression Database")]
public class ProgressionDatabase : ScriptableObject
{
    public List<LevelRewardData> levelRewards;

    public List<BadgeData> badges;
}