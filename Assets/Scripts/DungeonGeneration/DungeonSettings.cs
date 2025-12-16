using UnityEngine;
using System.Collections.Generic;
using Ares; 

[CreateAssetMenu(fileName = "DungeonSettings", menuName = "Ares/Dungeon Settings")]
public class DungeonSettings : ScriptableObject
{
    [Header("Room Generation")]
    public int minNumberOfRooms = 3;
    public int maxNumberOfRooms = 8;

    [Header("Location & Background")]
    public MissionLocationData locationData;
    public MissionType missionType;
    public MissionDifficulty missionDifficulty;
}