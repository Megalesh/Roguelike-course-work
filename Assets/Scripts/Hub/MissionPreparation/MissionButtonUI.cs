using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class MissionButtonUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI buttonText;

    private MissionData missionData;
    private Action<MissionData> onClickCallback;

    public void Initialize(MissionData mission, Action<MissionData> clickCallback)
    {
        missionData = mission;
        onClickCallback = clickCallback;

        if (buttonText != null)
        {
            buttonText.text = $"Location: {mission.locationData.locationName}, Difficulty: {mission.difficulty}, Type: {mission.type}";
        }

        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnClick);
        }
    }

    private void OnClick()
    {
        onClickCallback?.Invoke(missionData);
    }
}