using Ares;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "HiredHeroData", menuName = "Ares/Hired Hero Data")]
public class HiredHeroData : ScriptableObject
{
    [Header("Hero Identity")]
    public Actor baseActorPrefab;
    public string actorPrefabResourcePath;
    public GameObject baseHeroPrefab;
    public string heroName;
    public Sprite heroIcon;

    [Header("Skills")]
    public List<AbilityData> unlockedSkills = new List<AbilityData>();
    public List<AbilityData> selectedSkills = new List<AbilityData>();

    [Header("Stats (Optional)")]
    public int currentLevel = 1;
    public float savedMaxHP;
    public float savedAttack;
    public float savedDefense;
    public float savedSpeed;
    public float savedCrit;

    [Header("Equipment Upgrade Levels")]
    public int weaponUpgradeLevel = 0;
    public int armorUpgradeLevel = 0;

    public void Initialize(Actor actorPrefab, string baseHeroPath, string generatedName, List<AbilityData> initialUnlockedSkills, GameObject heroPrefab)
    {
        baseActorPrefab = actorPrefab;
        actorPrefabResourcePath = baseHeroPath;
        baseHeroPrefab = heroPrefab;
        heroName = generatedName;
        heroIcon = actorPrefab.Icon;

        Actor tempActor = Instantiate(actorPrefab);
        tempActor.SetupStats();

        savedMaxHP = actorPrefab.MaxHP;
        Debug.Log(savedMaxHP);
        tempActor.Stats.TryGetValue("Attack", out Stat attackStat);
        savedAttack = attackStat?.Value ?? 0;
        tempActor.Stats.TryGetValue("Defense", out Stat defenseStat);
        savedDefense = defenseStat?.Value ?? 0;
        tempActor.Stats.TryGetValue("Speed", out Stat speedStat);
        savedSpeed = speedStat?.Value ?? 0;
        tempActor.Stats.TryGetValue("Crit", out Stat critStat);
        savedCrit = critStat?.Value ?? 0;

        UnityEngine.Object.DestroyImmediate(tempActor.gameObject);

        weaponUpgradeLevel = 0;
        armorUpgradeLevel = 0;

        unlockedSkills.Clear();
        unlockedSkills.AddRange(initialUnlockedSkills);

        selectedSkills.Clear();
        for (int i = 0; i < Mathf.Min(4, unlockedSkills.Count); i++)
        {
            selectedSkills.Add(unlockedSkills[i]);
        }
    }
    public bool UnlockSkill(AbilityData skillToUnlock)
    {
        if (unlockedSkills.Contains(skillToUnlock))
        {
            return false;
        }

        HeroInfoData heroInfo = GetHeroInfoData();
        if (heroInfo != null && heroInfo.allPossibleSkills.Contains(skillToUnlock))
        {
            unlockedSkills.Add(skillToUnlock);
            SaveManager.Instance.SaveGame();
            return true;
        }
        else
        {
            return false;
        }
    }
    public void ToggleSkillSelection(AbilityData skillToToggle)
    {
        if (!unlockedSkills.Contains(skillToToggle))
        {
            return;
        }

        if (selectedSkills.Contains(skillToToggle))
        {
            selectedSkills.Remove(skillToToggle);
        }
        else if (selectedSkills.Count < 4)
        {
            selectedSkills.Add(skillToToggle);
        }
        SaveManager.Instance.SaveGame();
    }
    private HeroInfoData GetHeroInfoData()
    {
        foreach (HeroInfoData info in HiredHeroManager.Instance.heroInfoDataList) 
        {
            if (info.baseActor == baseActorPrefab)
            {
                return info;
            }
        }
        return null;
    }
    public Actor GetActorForBattle()
    {
        Actor battleActor = UnityEngine.Object.Instantiate(baseActorPrefab);
        battleActor.DisplayName = heroName;

        return battleActor;
    }
}