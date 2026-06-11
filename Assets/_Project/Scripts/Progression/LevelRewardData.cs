using System;

[Serializable]
public class LevelRewardData
{
    public int level;

    public int xpRequired;

    public UnlockType unlockType;

    public string unlockId;
}