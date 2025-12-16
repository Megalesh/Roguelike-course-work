using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryPanel : MonoBehaviour
{
    [System.Serializable]
    public struct UISlot
    {
        public Image iconImage;
        public TextMeshProUGUI countText;
    }

    public List<UISlot> uiSlots;

    public void RefreshUI(List<InventorySlot> inventorySlots)
    {
        if (inventorySlots.Count != uiSlots.Count)
        {
            return;
        }

        for (int i = 0; i < inventorySlots.Count; i++)
        {
            var invSlot = inventorySlots[i];
            var uiSlot = uiSlots[i];

            if (invSlot.item != null)
            {
                uiSlot.iconImage.sprite = invSlot.item.icon;
                uiSlot.iconImage.enabled = true;
                uiSlot.countText.text = invSlot.count.ToString();
            }
            else
            {
                uiSlot.iconImage.enabled = false;
                uiSlot.countText.text = "";
            }
        }
    }
}
