using UnityEngine;
using System.Collections.Generic;
using Ares;

[CreateAssetMenu(fileName = "MissionLocationData", menuName = "Ares/Mission Location Data")]
public class MissionLocationData : ScriptableObject
{
    [Header("Display & Background")]
    public string locationName;
    public string locationDescription;
    public GameObject backgroundSprite; 
    public Material backgroundMaterial; 

    [Header("Enemy Groups")]
    [Tooltip("Possible enemy group prefab names (loaded from Resources) for this location")]
    public List<string> possibleEnemyGroupPrefabNames = new List<string>();

    [Header("Battle Rules Override (Optional)")]
    public BattleRules battleRulesOverride;

    [Header("Other Location-Specific Data")]
    public List<AudioClip> ambientSounds;
}