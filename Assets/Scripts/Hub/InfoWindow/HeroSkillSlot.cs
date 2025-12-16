using UnityEngine;
using UnityEngine.UI;
using Ares;

public class SkillSlotUI : MonoBehaviour
{
    [Header("UI References")]
    public Image skillIconImage;
    public Text skillNameText;

    private AbilityData skillData;
    private HiredHeroData heroData;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnSkillSlotClicked);
    }

    public void Initialize(AbilityData data, HiredHeroData hData)
    {
        skillData = data;
        heroData = hData;

        if (skillIconImage != null && data.Icon != null)
        {
            skillIconImage.sprite = data.Icon;
        }
        if (skillNameText != null)
        {
            skillNameText.text = data.DisplayName;
        }

        bool isUnlocked = heroData.unlockedSkills.Contains(data);
        button.interactable = isUnlocked;
        if (skillIconImage != null)
        {
            skillIconImage.color = isUnlocked ? Color.white : Color.gray;
        }
        if (skillNameText != null)
        {
            skillNameText.color = isUnlocked ? Color.white : Color.gray;
        }

        bool isSelected = heroData.selectedSkills.Contains(data);
        Transform selectedIndicator = transform.Find("SelectedIndicator"); 
        if (selectedIndicator != null)
        {
            selectedIndicator.gameObject.SetActive(isSelected);
        }
    }

    private void OnSkillSlotClicked()
    {
        if (skillData == null || heroData == null) return;

        if (!heroData.unlockedSkills.Contains(skillData))
        {
            Debug.Log($"{skillData.DisplayName} is not unlocked.");
            return; 
        }

        heroData.ToggleSkillSelection(skillData);

        Transform selectedIndicator = transform.Find("SelectedIndicator");
        if (selectedIndicator != null)
        {
            selectedIndicator.gameObject.SetActive(heroData.selectedSkills.Contains(skillData));
        }
    }
}