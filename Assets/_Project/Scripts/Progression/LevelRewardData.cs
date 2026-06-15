using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelRewardData
{
    public int
        level;

    public int
        xpRequired;

    public List<UnlockReward>
        rewards =
            new();
}