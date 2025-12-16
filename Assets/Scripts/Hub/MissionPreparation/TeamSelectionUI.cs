using Ares; 
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TeamSelectionUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject teamSelectionPanel;
    public Transform teamSlotsParent; 
    public GameObject teamSlotPrefab; 
    public Button startMissionButton; 
    public Button cancelButton;

    private List<HiredHeroData> selectedHeroes = new List<HiredHeroData>(new HiredHeroData[4]); 
    private int activeSlotIndex = -1; 
    private MissionData currentMissionData;

    public static TeamSelectionUI Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        teamSelectionPanel.SetActive(false); 
    }

    public void OpenSelection(MissionData mission)
    {
        currentMissionData = mission;
        teamSelectionPanel.SetActive(true);
        selectedHeroes.Clear();
        selectedHeroes.AddRange(new HiredHeroData[4]);
        activeSlotIndex = -1; 

        RefreshTeamSlots();
        startMissionButton.interactable = false;
    }

    private void RefreshTeamSlots()
    {
        foreach (Transform child in teamSlotsParent)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < 4; i++)
        {
            GameObject slotGO = Instantiate(teamSlotPrefab, teamSlotsParent);
            TeamSlotUI slotScript = slotGO.GetComponent<TeamSlotUI>();
            if (slotScript != null)
            {
                slotScript.Initialize(i, selectedHeroes[i], this);
                slotScript.SetActive(false);
            }
        }
    }

    public void SetActiveSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= 4) return;

        if (activeSlotIndex >= 0 && activeSlotIndex < teamSlotsParent.childCount)
        {
            TeamSlotUI oldActiveSlot = teamSlotsParent.GetChild(activeSlotIndex).GetComponent<TeamSlotUI>();
            oldActiveSlot?.SetActive(false);
        }

        activeSlotIndex = slotIndex;

        if (activeSlotIndex >= 0 && activeSlotIndex < teamSlotsParent.childCount)
        {
            TeamSlotUI newActiveSlot = teamSlotsParent.GetChild(activeSlotIndex).GetComponent<TeamSlotUI>();
            newActiveSlot?.SetActive(true);
        }
    }

    public void AddHeroToActiveSlot(HiredHeroData hero)
    {
        if (activeSlotIndex == -1 || activeSlotIndex >= 4) 
        {
            return;
        }

        if (selectedHeroes.Contains(hero))
        {
            return; 
        }


        selectedHeroes[activeSlotIndex] = hero;

        if (activeSlotIndex >= 0 && activeSlotIndex < teamSlotsParent.childCount)
        {
            TeamSlotUI slotScript = teamSlotsParent.GetChild(activeSlotIndex).GetComponent<TeamSlotUI>();
            slotScript?.SetHero(hero);
        }

        bool allSlotsFilled = selectedHeroes.All(h => h != null);
        startMissionButton.interactable = allSlotsFilled;

    }

    public void AddHeroToFirstFreeSlot(HiredHeroData hero)
    {
        if (selectedHeroes.Contains(hero))
        {
            return; 
        }

        int freeSlotIndex = selectedHeroes.FindIndex(h => h == null);
        if (freeSlotIndex != -1)
        {
            int oldActiveIndex = activeSlotIndex;
            SetActiveSlot(freeSlotIndex); 
            AddHeroToActiveSlot(hero);
        }
    }
    public void ReceiveHeroForSelection(HiredHeroData hero)
    {
        if (activeSlotIndex != -1)
        {
            AddHeroToActiveSlot(hero);
        }
        else
        {
            AddHeroToFirstFreeSlot(hero);
        }
    }

    public void OnStartMissionButtonClicked()
    {
        if (selectedHeroes.Count(h => h != null) == 4)
        {
            MissionData currentMission = MissionManager.Instance.GetCurrentMission();
            if (currentMission == null)
            {
                return;
            }

            DungeonSceneManager.incomingMissionData = currentMission;
            DungeonSceneManager.incomingParty = selectedHeroes;

            SceneManager.LoadScene("GameScene");
        }
    }

    public void OnCancelButtonClicked()
    {
        teamSelectionPanel.SetActive(false);
        MissionSelectionUI.Instance?.OpenSelection();
    }
}