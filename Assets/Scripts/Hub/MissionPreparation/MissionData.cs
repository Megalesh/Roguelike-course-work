using UnityEngine;
using Ares;

[CreateAssetMenu(fileName = "GeneratedMissionData", menuName = "Ares/Generated Mission Data")] 
public class MissionData : ScriptableObject
{
    [Header("Basic Info")]
    public string missionName;
    public string missionDescription;

    [Header("Generated Parameters")]
    public MissionType type; 
    public MissionDifficulty difficulty;
    public MissionLocationData locationData; 

    [Header("Battle Setup (Filled during generation)")]
    [HideInInspector] public string enemyGroupPrefabName; 
    [HideInInspector] public GameObject background;
}

public enum MissionType { Scouting }
public enum MissionDifficulty { Easy, Normal, Hard, Expert }