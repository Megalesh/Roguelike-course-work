using Ares;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HeroSkillSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI References")]
    public Image skillIconImage;
    public TextMeshProUGUI skillNameText;

    [Header("Tooltip")]
    public GameObject tooltipPrefab; 
    private GameObject currentTooltip;
    private EventTrigger eventTrigger;

    private AbilityData skillData;
    private HiredHeroData heroData;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnSkillSlotClicked);
        eventTrigger = GetComponent<EventTrigger>();
        if (eventTrigger == null)
        {
            eventTrigger = gameObject.AddComponent<EventTrigger>();
        }

        AddEvent(EventTriggerType.PointerEnter, OnPointerEnter);
        AddEvent(EventTriggerType.PointerExit, OnPointerExit);
    }

    private void AddEvent(EventTriggerType type, System.Action<PointerEventData> action)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = type;
        entry.callback.AddListener((BaseEventData baseData) => {
            if (baseData is PointerEventData pointerData)
            {
                action(pointerData);
            }
        });
        eventTrigger.triggers.Add(entry);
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

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (skillData == null || currentTooltip != null) return;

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
            Debug.LogError("Canvas not found!");
            return;
        }

        RectTransform slotRect = GetComponent<RectTransform>();
        RectTransform tooltipRect = currentTooltip.GetComponent<RectTransform>();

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

    private void OnSkillSlotClicked()
    {
        if (skillData == null || heroData == null) return;

        if (!heroData.unlockedSkills.Contains(skillData))
        {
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