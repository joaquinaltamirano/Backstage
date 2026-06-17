using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ConversationBlock
{
    [Header("Type")]
    public ConversationBlockType
        Type;

    [Header("Enemy")]
    [TextArea]
    public List<string>
        EnemyMessages =
            new();

    [Header("Player Options")]
    public List<PlayerOption>
        Options =
            new();

    [Header("Flow")]
    public int
        NextBlockIndex =
            -1;

    public bool
        CanExit =
            true;
}