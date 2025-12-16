using UnityEngine;
using System.Collections.Generic;
using Ares;
using UnityEngine.SceneManagement; 

public class DungeonSceneManager : MonoBehaviour
{
    [Header("References")]
    public GameObject dungeonGenerator;
    public GameObject partyManager;
    public GameObject mainPanel;
    public GameObject mainCamera;
    public GameObject team;
    public ProgressManager progressManager;

    [Header("Data (Received from Hub)")]
    public static MissionData incomingMissionData; 
    public static List<HiredHeroData> incomingParty; 

    public List<Ability> avaliableAbilities;

    private void Start()
    {
        if (incomingMissionData == null)
        {
            Debug.LogError("DungeonSceneManager: No MissionData received from Hub!");
            return;
        }

        if (incomingParty == null || incomingParty.Count == 0)
        {
            Debug.LogError("DungeonSceneManager: No party received from Hub!");
            return;
        }

        DungeonSettings dungeonSettings = CreateDungeonSettingsFromMission(incomingMissionData);
        Debug.Log($"DungeonSceneManager: incomingParty count = {incomingParty?.Count ?? 0}");
        Vector3 heroPosition = new Vector3(-4.5f, 0f, 0f);
        Transform camHero = null;
        progressManager.missionPartyData = incomingParty;
        foreach (HiredHeroData h in incomingParty)
        {
            Debug.Log("[DungeonSceneManager] Before Instantiate");
            GameObject heroGO = Object.Instantiate(h.baseHeroPrefab, team.transform);
            Debug.Log("[DungeonSceneManager] After Instantiate");
            heroGO.transform.localPosition = heroPosition;
            heroPosition += new Vector3(1.5f, 0f, 0f);

            Actor battleActorInstance = heroGO.GetComponent<Actor>();

            //battleActorInstance.MaxHP = 100;

            //h.baseActorPrefab.Stats.TryGetValue("Attack", out Stat damageStat);
            //h.baseActorPrefab.Stats.TryGetValue("Defense", out Stat defenceStat);

            //battleActorInstance.Stats["Attack"].Value = damageStat;
            //battleActorInstance.Stats["Defense"].Value = defenceStat;

            foreach (AbilityData data in h.selectedSkills)
            {
                heroGO.GetComponent<Actor>().allowedAbilitiesForMission.Add(data);
            }
            camHero = heroGO.transform;
        }
        if (camHero != null)
        {
            mainCamera.GetComponent<CameraFollow>().target = camHero;
        }

        if (dungeonGenerator != null)
        {
            dungeonGenerator.GetComponent<DungeonGenerator>().settings = dungeonSettings;
            dungeonGenerator.SetActive(true);
        }
        partyManager.SetActive(true);
        mainPanel.SetActive(true);

        incomingMissionData = null;
        incomingParty = null;
    }

    private DungeonSettings CreateDungeonSettingsFromMission(MissionData mission)
    {
        DungeonSettings settings = ScriptableObject.CreateInstance<DungeonSettings>();

        settings.locationData = mission.locationData;

        switch (mission.difficulty)
        {
            case MissionDifficulty.Easy:
                settings.minNumberOfRooms = 7;
                settings.maxNumberOfRooms = 9;
                break;
            case MissionDifficulty.Normal:
                settings.minNumberOfRooms = 10;
                settings.maxNumberOfRooms = 12;
                break;
            case MissionDifficulty.Hard:
                settings.minNumberOfRooms = 13;
                settings.maxNumberOfRooms = 15;
                break;
            case MissionDifficulty.Expert:
                settings.minNumberOfRooms = 16;
                settings.maxNumberOfRooms = 18;
                break;
            default:
                settings.minNumberOfRooms = 2;
                settings.maxNumberOfRooms = 3;
                break;
        }

        return settings;
    }
}