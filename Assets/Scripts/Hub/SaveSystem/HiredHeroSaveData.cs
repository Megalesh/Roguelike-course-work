using Ares;
using System;
using System.Collections.Generic;
using UnityEngine; 

[Serializable]
public class HiredHeroSaveData
{
    public string actorPrefabResourcePath; 

    public string heroName;
    public List<string> unlockedSkillNames = new List<string>();
    public List<string> selectedSkillNames = new List<string>();

    public float savedMaxHP;
    public float savedAttack;
    public float savedDefense;
    public float savedSpeed;
    public float savedCrit;

    public int weaponUpgradeLevel;
    public int armorUpgradeLevel;

    public HiredHeroSaveData(HiredHeroData heroData)
    {
        actorPrefabResourcePath = heroData.actorPrefabResourcePath;

        heroName = heroData.heroName;

        unlockedSkillNames = new List<string>();
        foreach (var skill in heroData.unlockedSkills)
        {
            unlockedSkillNames.Add(skill.name);
        }

        selectedSkillNames = new List<string>();
        foreach (var skill in heroData.selectedSkills)
        {
            selectedSkillNames.Add(skill.name);
        }

        savedMaxHP = heroData.savedMaxHP;
        savedAttack = heroData.savedAttack;
        savedDefense = heroData.savedDefense;
        savedSpeed = heroData.savedSpeed;
        savedCrit = heroData.savedCrit;

        weaponUpgradeLevel = heroData.weaponUpgradeLevel;
        armorUpgradeLevel = heroData.armorUpgradeLevel;
    }

    public HiredHeroData CreateHiredHeroData(List<HeroInfoData> allHeroInfoData)
    {
        Actor loadedActorPrefab = Resources.Load<Actor>(actorPrefabResourcePath); 
        GameObject loadedHeroPrefab = Resources.Load<GameObject>(actorPrefabResourcePath); 

        if (loadedActorPrefab == null)
        {
            Debug.LogError($"Could not load Actor prefab from Resources: {actorPrefabResourcePath}");
            return null;
        }

        if (loadedHeroPrefab == null)
        {
            Debug.LogError($"Could not load Hero GameObject prefab from Resources: {actorPrefabResourcePath}"); 
            return null;
        }

        HeroInfoData heroInfo = allHeroInfoData.Find(info => info.baseActor == loadedActorPrefab);

        if (heroInfo == null)
        {
            Debug.LogError($"Could not find HeroInfoData for Actor loaded from path: {actorPrefabResourcePath}");
            return null;
        }

        HiredHeroData newHiredHero = ScriptableObject.CreateInstance<HiredHeroData>();
        newHiredHero.name = loadedActorPrefab.name + "_HiredData";

        List<AbilityData> restoredUnlockedSkills = new List<AbilityData>();
        foreach (string skillName in unlockedSkillNames)
        {
            AbilityData skill = Array.Find(heroInfo.allPossibleSkills, s => s.name == skillName);
            if (skill != null)
            {
                restoredUnlockedSkills.Add(skill);
            }
            else
            {
                Debug.LogWarning($"Could not find AbilityData named {skillName} for hero {heroName}");
            }
        }

        List<AbilityData> restoredSelectedSkills = new List<AbilityData>();
        foreach (string skillName in selectedSkillNames)
        {
            AbilityData skill = restoredUnlockedSkills.Find(s => s.name == skillName);
            if (skill != null)
            {
                restoredSelectedSkills.Add(skill);
            }
            else
            {
                Debug.LogWarning($"Could not find selected AbilityData named {skillName} for hero {heroName}");
            }
        }
        newHiredHero.Initialize(loadedActorPrefab, actorPrefabResourcePath, heroName, restoredUnlockedSkills, loadedHeroPrefab);

        newHiredHero.savedMaxHP = savedMaxHP;
        newHiredHero.savedAttack = savedAttack;
        newHiredHero.savedDefense = savedDefense;
        newHiredHero.savedSpeed = savedSpeed;
        newHiredHero.savedCrit = savedCrit;
        newHiredHero.weaponUpgradeLevel = weaponUpgradeLevel;
        newHiredHero.armorUpgradeLevel = armorUpgradeLevel;

        newHiredHero.selectedSkills.Clear();
        newHiredHero.selectedSkills.AddRange(restoredSelectedSkills);

        return newHiredHero;
    }
}