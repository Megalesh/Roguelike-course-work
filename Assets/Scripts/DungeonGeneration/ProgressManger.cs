using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using System.Collections.Generic;
using Ares;
using Ares.Examples;
using System.Linq; 

public class ProgressManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject exitButton;

    [Header("Mission")]
    public MissionType missionType;
    public float completionThreshold = 0.9f; 

    public DungeonGenerator dungeonGenerator;
    public BattleManagerTemplate battleManagerTemplate;
    public Inventory inventory;

    private int totalRoomsToVisit = 0; 
    public int visitedRoomsCount = 0; 
    private int totalBattlesForSlayMission = 0;
    public int completedBattlesCount = 0;

    public List<HiredHeroData> missionPartyData;
    private bool missionCompleted = false;

    private void Start()
    {
        exitButton.SetActive(false);

        MissionData currentMission = MissionManager.Instance.GetCurrentMission();
        if (currentMission != null)
        {
            missionType = currentMission.type;
            Debug.Log($"ProgressManager: Mission type set to {missionType}");
        }

        InitializeMissionGoal();

        battleManagerTemplate.OnAnyBattleEnd += OnBattleEnded;
        exitButton.GetComponent<Button>().onClick.AddListener(OnExitButtonClicked);
    }

    private void OnDestroy()
    {
        battleManagerTemplate.OnAnyBattleEnd -= OnBattleEnded;
        
    }

    private void OnBattleEnded(bool playerWon)
    {
        if (!playerWon)
        {
            CompleteMission(true);
        }
    }

    private void InitializeMissionGoal()
    {
        switch (missionType)
        {
            case MissionType.Scouting: 
                totalRoomsToVisit = dungeonGenerator.dungeon.GetRooms().Count;
                Debug.Log($"ProgressManager: Initialized Espionage goal. Total rooms to visit: {totalRoomsToVisit}");
                break;

            default:
                Debug.LogWarning($"ProgressManager: Unknown mission type {missionType}");
                break;
        }
    }

    private void CompleteMission(bool isDead)
    {
        if (missionCompleted) return;

        exitButton.GetComponent<Button>().onClick.AddListener(OnExitButtonClicked);

        missionCompleted = true;
        Debug.Log("ProgressManager: Mission completed (based on battle wins)!");

        if (!isDead)
        {
            exitButton.SetActive(true);
        }
        else
        {
            if (HiredHeroManager.Instance != null)
            {
                foreach (HiredHeroData heroData in missionPartyData)
                {
                    if (heroData != null)
                    {
                        HiredHeroManager.Instance.RemoveHero(heroData);
                        Debug.Log($"ProgressManager: Removed {heroData.heroName} from hired list due to death.");
                    }
                }

                HiredHeroesUI hiredUI = FindObjectOfType<HiredHeroesUI>();
                if (hiredUI != null)
                {
                    hiredUI.RefreshTeamDisplay();
                }
                else
                {
                    Debug.LogWarning("ProgressManager: HiredHeroesUI not found to refresh team display.");
                }
            }
            else
            {
                Debug.LogError("ProgressManager: HiredHeroManager.Instance is null! Cannot remove heroes.");
            }
        }
    }

    public void CheckScoutingGoal()
    {
        totalRoomsToVisit = dungeonGenerator.dungeon.GetRooms().Count;
        if (totalRoomsToVisit > 0)
        {
            float visitPercentage = (float)visitedRoomsCount / totalRoomsToVisit;
            Debug.Log(visitPercentage);
            if (visitPercentage >= completionThreshold)
            {
                CompleteMission(false);
            }
        }
    }

    public void OnExitButtonClicked()
    {
        if (missionCompleted)
        {
            CollectResourcesFromBattle();

            EndDungeon();

            SceneManager.LoadScene("HubScene"); 
        }
    }

    private void CollectResourcesFromBattle()
    {
        int earnedMoney = 0;
        int earnedSteel = 0;
        int earnedLeather = 0;
        int earnedScrolls = 0;

        foreach (var slot in inventory.slots)
        {
            if (slot.item == null) continue; 

            string itemName = slot.item.name.ToLower(); 
            if (itemName.Contains("money"))
            {
                earnedMoney += slot.count;
            }
            else if (itemName.Contains("steel"))
            {
                earnedSteel += slot.count;
            }
            else if (itemName.Contains("leather"))
            {
                earnedLeather += slot.count;
            }
            else if (itemName.Contains("scroll"))
            {
                earnedScrolls += slot.count;
            }
        }

            HubResources resources = HubResourcesManager.Instance.GetResources();
        if (resources != null)
        {
            resources.AddMoney(earnedMoney);
            resources.AddSteel(earnedSteel);
            resources.AddLeather(earnedLeather);
            resources.AddScrolls(earnedScrolls);
            Debug.Log($"ProgressManager: Collected resources - Money: {earnedMoney}, Steel: {earnedSteel}, Leather: {earnedLeather}, Scrolls: {earnedScrolls}");
        }
        else
        {
            Debug.LogError("ProgressManager: Could not get HubResources to add collected resources.");
        }

        SaveManager.Instance?.SaveGame();
    }

    private void EndDungeon()
    {
        Debug.Log("ProgressManager: Ending dungeon.");
    }
}