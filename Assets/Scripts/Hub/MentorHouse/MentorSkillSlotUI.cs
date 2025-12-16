using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Ares;

public class MentorSkillSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI References")]
    public Image skillIconImage;
    public TextMeshProUGUI skillNameText;
    public TextMeshProUGUI skillCostMoneyText;
    public TextMeshProUGUI skillCostScrollsText;
    public Image lockOverlay;
    public Button skillButton;
    public Image money;
    public Image scrolls;

    [Header("Tooltip")]
    public GameObject tooltipPrefab; 
    private GameObject currentTooltip;

    private HiredHeroData heroData;
    private AbilityData skillData;

    public void Initialize(HiredHeroData hero, AbilityData skill)
    {
        heroData = hero;
        skillData = skill;

        if (skillIconImage != null && skill.Icon != null)
        {
            skillIconImage.sprite = skill.Icon;
        }
        if (skillNameText != null)
        {
            skillNameText.text = skill.DisplayName;
        }

        bool isUnlocked = heroData.unlockedSkills.Contains(skill);

        lockOverlay.gameObject.SetActive(!isUnlocked);
        money.gameObject.SetActive(!isUnlocked);
        scrolls.gameObject.SetActive(!isUnlocked);
        skillButton.gameObject.SetActive(!isUnlocked);

        if (!isUnlocked)
        {
            int costMoney = 100;
            int costScrolls = 1; 

            if (skillCostMoneyText != null)
            {
                skillCostMoneyText.text = costMoney.ToString();
            }
            if (skillCostScrollsText != null)
            {
                skillCostScrollsText.text = costMoney.ToString();
            }

            HubResources resources = HubResourcesManager.Instance.GetResources();
            bool canAfford = resources.CanAffordMoney(costMoney) && resources.CanAffordScrolls(costScrolls);
            skillButton.interactable = canAfford;
        }
    }

    public void OnSkillButtonClick()
    {
        OnPointerExit(null);
        if (heroData.unlockedSkills.Contains(skillData))
        {
            return;
        }

        int costMoney = 100;
        int costScrolls = 1;

        HubResources resources = HubResourcesManager.Instance.GetResources();
        if (resources.CanAffordMoney(costMoney) && resources.CanAffordScrolls(costScrolls))
        {
            resources.SpendMoney(costMoney);
            resources.SpendScrolls(costScrolls);

            heroData.UnlockSkill(skillData);

            MentorUI.Instance?.UpdateMentorDisplay(heroData);

            HiredHeroesUI hiredUI = FindObjectOfType<HiredHeroesUI>();
            hiredUI?.RefreshTeamDisplay();
            SaveManager.Instance.SaveGame();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (skillData == null) return;

        if (currentTooltip != null)
        {
            if (currentTooltip != null && currentTooltip.gameObject != null)
            {
                Destroy(currentTooltip);
            }
        }

        currentTooltip = Instantiate(tooltipPrefab, transform.root);
        currentTooltip.SetActive(true);

        TextMeshProUGUI tooltipText = currentTooltip.GetComponentInChildren<TextMeshProUGUI>();
        if (tooltipText != null)
        {
            tooltipText.text = skillData.Description;
        }

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            return;
        }

        RectTransform tooltipRect = currentTooltip.GetComponent<RectTransform>();

        RectTransform slotRect = GetComponent<RectTransform>();

        Vector3 slotWorldPos = slotRect.TransformPoint(Vector3.zero);
        Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, slotWorldPos);

        Vector2 localTooltipPos;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.GetComponent<RectTransform>(), screenPos, canvas.worldCamera, out localTooltipPos))
        {
            float slotHeight = slotRect.rect.height;
            tooltipRect.anchoredPosition = localTooltipPos + new Vector2(0, slotHeight + 25);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (currentTooltip != null)
        {
            Destroy(currentTooltip);
            currentTooltip = null;
        }
    }
}