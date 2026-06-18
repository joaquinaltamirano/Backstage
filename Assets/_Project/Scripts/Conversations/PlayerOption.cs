using System;
using UnityEngine;

[Serializable]
public class
PlayerOption
{
    public string
        OptionText;

    [TextArea]
    public string
        PlayerBubbleText;

    [Header("Economy")]
    public int
        CoinReward;

    [Header("Flow")]
    public int
        NextBlockIndex =
            -1;

    [Header("UI")]
    public Sprite OptionImage;
}