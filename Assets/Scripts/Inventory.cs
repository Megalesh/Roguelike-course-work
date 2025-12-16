using Ares;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventorySlot
{
    public ItemData item;
    public int count;
}

public class Inventory : MonoBehaviour
{
    public List<InventorySlot> slots = new List<InventorySlot>();

    public void AddItem(ItemData item, int amount)
    {
        var slot = slots.Find(s => s.item == item);
        if (slot != null)
        {
            slot.count += amount;
            UpdateUI();
        }
    }

    public int GetItemCount(ItemData item)
    {
        var slot = slots.Find(s => s.item == item);
        return slot?.count ?? 0;
    }

    public void UpdateUI()
    {
        var uiManager = FindObjectOfType<InventoryPanel>();
        if (uiManager != null)
            uiManager.RefreshUI(slots);
    }

    private void Awake()
    {
        foreach (var slot in slots)
        {
            if (slot.item == null)
            {
                Debug.LogError("Один из слотов инвентаря не имеет ItemData!");
            }
            slot.count = 0;
        }
        UpdateUI();
    }
}