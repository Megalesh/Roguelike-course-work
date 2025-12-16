using Ares;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MissionManager : MonoBehaviour
{
    [Header("Generation Settings")]
    public int numberOfMissionsToGenerate = 3;
    public List<MissionType> availableTypes = new List<MissionType> { MissionType.Scouting}; 
    public List<MissionDifficulty> availableDifficulties = new List<MissionDifficulty> { MissionDifficulty.Easy, MissionDifficulty.Normal, MissionDifficulty.Hard };
    public List<MissionLocationData> availableLocationDatas = new List<MissionLocationData>();

    [Header("Generated Missions")]
    public List<MissionData> availableMissions = new List<MissionData>();

    [Header("Current Mission")]
    public MissionData currentMission;

    public static MissionManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        GenerateMissions();
    }

    public void GenerateMissions()
    {
        availableMissions.Clear();

        for (int i = 0; i < numberOfMissionsToGenerate; i++)
        {
            MissionType type = availableTypes[Random.Range(0, availableTypes.Count)];
            MissionDifficulty difficulty = availableDifficulties[Random.Range(0, availableDifficulties.Count)];
            MissionLocationData locationData = availableLocationDatas[Random.Range(0, availableLocationDatas.Count)];

            MissionData newMission = ScriptableObject.CreateInstance<MissionData>();
            newMission.name = $"Mission_{type}_{difficulty}_{locationData.locationName}";
            newMission.missionName = $"{difficulty} {type} in {locationData.locationName}";
            newMission.missionDescription = $"Complete the {type} objective in the {locationData.locationName}. Difficulty: {difficulty}.";
            newMission.type = type;
            newMission.difficulty = difficulty;
            newMission.locationData = locationData;

            if (locationData.possibleEnemyGroupPrefabNames.Count > 0)
            {
                newMission.enemyGroupPrefabName = locationData.possibleEnemyGroupPrefabNames[Random.Range(0, locationData.possibleEnemyGroupPrefabNames.Count)];
            }
            else
            {
                newMission.enemyGroupPrefabName = "EnemyGroups/DummyGroup";
            }

            newMission.background = locationData.backgroundSprite;

            availableMissions.Add(newMission);
        }
    }

    public void SetCurrentMission(MissionData mission)
    {
        currentMission = mission;
    }

    public MissionData GetCurrentMission()
    {
        return currentMission;
    }

    public void OnMissionCompleted()
    {
        GenerateMissions(); 
    }
}