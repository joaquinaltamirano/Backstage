using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EventDatabase", menuName = "Backstage/Event Database")]
public class EventDatabase : ScriptableObject
{
    public List<EventData> Events;
}