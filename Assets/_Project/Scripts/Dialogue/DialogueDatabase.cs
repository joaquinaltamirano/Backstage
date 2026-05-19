using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueDatabase", menuName = "Backstage/Dialogue Database")]
public class DialogueDatabase : ScriptableObject
{
    public List<DialogueSequenceData> Sequences;
}