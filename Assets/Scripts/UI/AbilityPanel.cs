using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using Ares;
using TMPro;
using System;

public class AbilitiesPanel : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image heroIcon;
    [SerializeField] private Button healButton;
    [SerializeField] private List<Button> abilitySlots = new List<Button>();
    [SerializeField] private ItemData foodItem;

    private StatsPanel statsPanel;

    private void Start()
    {
        if (PartyManager.Instance != null)
        {
            PartyManager.Instance.OnActiveCharacterChanged += OnActiveCharacterChanged;

            if (PartyManager.Instance.ActiveCharacter != null)
            {
                UpdateUI(PartyManager.Instance.ActiveCharacter);
            }
        }
        statsPanel = GameObject.Find("StatsPanel").GetComponent<StatsPanel>();
        healButton.onClick.AddListener(ConsumeFood);
    }

    private void OnDestroy()
    {
        if (PartyManager.Instance != null)
        {
            PartyManager.Instance.OnActiveCharacterChanged -= OnActiveCharacterChanged;
        }
    }

    private void OnActiveCharacterChanged(Actor activeActor)
    {
        UpdateUI(activeActor);
    }

    private void UpdateUI(Actor actor)
    {
        if (actor == null) return;

        heroIcon.sprite = actor.Icon;
        heroIcon.enabled = actor.Icon != null;

        AbilityData[] abilities = actor.allowedAbilitiesForMission.ToArray();

        for (int i = 0; i < abilitySlots.Count; i++)
        {
            if (i < abilities.Length && abilities[i] != null)
            {
                UpdateAbilitySlot(abilitySlots[i], abilities[i]);
            }
            else
            {
                abilitySlots[i].image.sprite = null;
                abilitySlots[i].interactable = false;
                //ClearButtonText(abilitySlots[i]);
            }
        }
    }

    private void ConsumeFood()
    {
        var inventory = FindObjectOfType<Inventory>();
        if (inventory != null && inventory.GetItemCount(foodItem) > 0)
        {
            inventory.AddItem(foodItem, -1);
            PartyManager.Instance.ActiveCharacter.Heal(Convert.ToInt32(PartyManager.Instance.ActiveCharacter.MaxHP * 0.05));
            statsPanel.UpdateStatUI(PartyManager.Instance.ActiveCharacter);
        }
    }

    private void UpdateAbilitySlot(Button slot, AbilityData ability)
    {
        if (slot.image != null)
        {
            slot.image.sprite = ability.Icon;
        }

        //var text = GetButtonTextComponent(slot);
        //if (text != null)
        //{
        //    text.text = ability.Data.name;
        //}
    }

    //private void ClearButtonText(Button slot)
    //{
    //    var text = GetButtonTextComponent(slot);
    //    if (text != null) text.text = "";
    //}

    private TMPro.TextMeshProUGUI GetButtonTextComponent(Button button)
    {
        return button.GetComponentInChildren<TMPro.TextMeshProUGUI>();
    }
}