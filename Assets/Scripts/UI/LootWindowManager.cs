using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using System;

public class LootWindowManager : MonoBehaviour
{
    [System.Serializable]
    public struct LootUISlot
    {
        public Image iconImage;
        public TextMeshProUGUI countText;
    }

    public LootUISlot[] lootSlots; 

    public static LootWindowManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public static void ShowLootStatic(List<InventorySlot> loot, Action TakeAllLoot)
    {
        if (Instance != null)
        {
            Instance.gameObject.SetActive(true);
            Instance.gameObject.GetComponentInChildren<Button>().onClick.AddListener(() => TakeAllLoot());
            Instance.ShowLoot(loot);
        }
    }

    public void ShowLoot(List<InventorySlot> loot)
    {

        if (loot == null)
        {
            return;
        }

        for (int i = 0; i < lootSlots.Length; i++)
        {
            if (lootSlots[i].iconImage != null)
                lootSlots[i].iconImage.enabled = false;
            if (lootSlots[i].countText != null)
                lootSlots[i].countText.text = "";
        }

        for (int i = 0; i < Mathf.Min(loot.Count, lootSlots.Length); i++)
        {
            var slot = loot[i];
            if (slot.item != null && slot.count > 0)
            {
                if (lootSlots[i].iconImage != null)
                {
                    lootSlots[i].iconImage.sprite = slot.item.icon;
                    lootSlots[i].iconImage.enabled = (slot.item.icon != null);
                }
                if (lootSlots[i].countText != null)
                {
                    lootSlots[i].countText.text = slot.count.ToString();
                }
            }
        }

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}