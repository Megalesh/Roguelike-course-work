using UnityEngine;
using UnityEngine.UI;
using TMPro; 
using System;
using Ares;

public class TeamSlotUI : MonoBehaviour
{
    [Header("UI References")]
    public Image heroIconImage;
    public TextMeshProUGUI heroNameText;
    public Image slotBackground;
    public Button slotButton;

    private int slotIndex;
    private HiredHeroData assignedHero;
    private TeamSelectionUI teamSelectionUI;

    public void Initialize(int index, HiredHeroData hero, TeamSelectionUI selectionUI)
    {
        slotIndex = index;
        teamSelectionUI = selectionUI;
        SetHero(hero);

        heroIconImage.gameObject.SetActive(true);
        slotBackground.gameObject.SetActive(false);

        if (slotButton != null)
        {
            slotButton.onClick.AddListener(OnSlotClicked);
        }
    }

    private void OnSlotClicked()
    {
        teamSelectionUI.SetActiveSlot(slotIndex);
    }

    public void SetHero(HiredHeroData hero)
    {
        assignedHero = hero;
        if (heroIconImage != null && hero != null)
        {
            heroIconImage.sprite = hero.heroIcon;
        }
        if (heroNameText != null && hero != null)
        {
            heroNameText.text = hero.heroName ?? "Empty";
        }
    }

    public void SetActive(bool isActive)
    {
        if (slotBackground != null)
        {
            slotBackground.gameObject.SetActive(isActive);
        }
    }

    public int GetSlotIndex()
    {
        return slotIndex;
    }

    public HiredHeroData GetAssignedHero()
    {
        return assignedHero;
    }
}