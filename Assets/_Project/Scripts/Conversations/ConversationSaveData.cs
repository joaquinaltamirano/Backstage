using System.Collections.Generic;
using System;

[Serializable]
public class ConversationSaveData
{
    public string ChatId;

    public string ConversationId;

    public int MessageOrder;

    public int CurrentBlockIndex;

    public bool IsCompleted;

    public List<int> SelectedOptions = new();

}