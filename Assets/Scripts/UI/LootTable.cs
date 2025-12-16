using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Loot/Loot Table")]
public class LootTable : ScriptableObject
{
    [System.Serializable]
    public class LootEntry
    {
        public ItemData item;
        public int minCount = 1;
        public int maxCount = 1;
        [Range(0f, 1f)] public float dropChance = 1f; 
    }

    public List<LootEntry> possibleLoot = new List<LootEntry>();

    [Header("Гарантированный минимум и максимум предметов в луте")]
    public int minItems = 1;
    public int maxItems = 3;
}