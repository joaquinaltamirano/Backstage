using UnityEngine;

[System.Serializable]
public class ChoiceOption
{
    [TextArea(2, 4)]
    public string
        Text;

    public int
        CoinReward =
            0;

    [TextArea(2, 4)]
    public string
        EnemyReply;
}