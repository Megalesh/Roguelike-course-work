using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Ares;

public class MissionSelectionUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject missionSelectionPanel;
    public Transform missionListContent;
    public GameObject missionButtonPrefab;
    public Button confirmMissionButton;

    private MissionData selectedMission;

    public static MissionSelectionUI Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        missionSelectionPanel.SetActive(false);
    }

    public void OpenSelection()
    {
        missionSelectionPanel.SetActive(true);
        RefreshMissionList();
        selectedMission = null;
        confirmMissionButton.interactable = false;
    }

    public void OnCloseButtonClicked()
    {
        this.gameObject.SetActive(false);
    }

    private void RefreshMissionList()
    {
        foreach (Transform child in missionListContent)
        {
            Destroy(child.gameObject);
        }

        List<MissionData> missions = MissionManager.Instance.availableMissions;
        foreach (MissionData mission in missions)
        {
            GameObject buttonGO = Instantiate(missionButtonPrefab, missionListContent);
            MissionButtonUI buttonScript = buttonGO.GetComponent<MissionButtonUI>();
            buttonScript.Initialize(mission, OnMissionClicked);
        }
    }

    private void OnMissionClicked(MissionData clickedMission)
    {
        selectedMission = clickedMission;
        confirmMissionButton.interactable = true;
    }


    public void OnConfirmButtonClicked()
    {
        if (selectedMission != null)
        {
            MissionManager.Instance.SetCurrentMission(selectedMission);
            missionSelectionPanel.SetActive(false); 
            TeamSelectionUI.Instance?.OpenSelection(selectedMission);
        }
    }

    public void OnCancelButtonClicked()
    {
        missionSelectionPanel.SetActive(false);
    }
}