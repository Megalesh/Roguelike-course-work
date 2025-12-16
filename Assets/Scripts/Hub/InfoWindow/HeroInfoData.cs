using UnityEngine;
using Ares; 

[CreateAssetMenu(fileName = "HeroInfoData", menuName = "Ares/Hero Info Data")]
public class HeroInfoData : ScriptableObject
{
    [Header("Hero Base")]
    public Actor baseActor;
    public GameObject baseHero;
    public string basePrefabPath;

    [Header("All Possible Skills (8)")]
    public AbilityData[] allPossibleSkills;

    [Header("Base Stats (Optional)")]
    public int baseMaxHP = 100;

    [Header("Random Names")]
    public HeroNameData nameData;
}