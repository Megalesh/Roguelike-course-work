using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Ares;

public class HiredHeroManager : MonoBehaviour
{
    [Header("Hero Pool")]
    public HeroPool heroPool;
    public List<HeroInfoData> heroInfoDataList;

    [Header("Team Data")]
    public List<HiredHeroData> hiredHeroes = new List<HiredHeroData>();

    public static HiredHeroManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public HiredHeroData HireHero(Actor actor)
    {
        HeroInfoData heroInfo = GetHeroInfoDataForActor(actor);
        if (heroInfo == null)
        {
            return null;
        }

        string randomName = heroInfo.nameData != null
            ? heroInfo.nameData.GenerateRandomName()
            : actor.DisplayName;

        HiredHeroData newHiredHero = ScriptableObject.CreateInstance<HiredHeroData>();
        newHiredHero.name = actor.name + "_HiredData";
        GameObject heroPrefab = heroInfo.baseHero;

        List<AbilityData> allSkills = new List<AbilityData>(heroInfo.allPossibleSkills);
        List<AbilityData> initialUnlockedSkills = new List<AbilityData>();
        for (int i = 0; i < 4 && allSkills.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, allSkills.Count);
            initialUnlockedSkills.Add(allSkills[randomIndex]);
            allSkills.RemoveAt(randomIndex);
        }
        newHiredHero.Initialize(actor, heroInfo.basePrefabPath, randomName, initialUnlockedSkills, heroPrefab);

        hiredHeroes.Add(newHiredHero);
        SaveManager.Instance.SaveGame();

        return newHiredHero;
    }

    private HeroInfoData GetHeroInfoDataForActor(Actor actor)
    {
        return heroInfoDataList.FirstOrDefault(info => info.baseActor == actor);
    }

    public void RemoveHero(HiredHeroData heroData)
    {
        if (hiredHeroes.Contains(heroData))
        {
            hiredHeroes.Remove(heroData);
            Destroy(heroData);
            SaveManager.Instance.SaveGame();
        }
    }

    public List<HiredHeroData> GetHiredHeroDataList()
    {
        return hiredHeroes;
    }

    public List<HiredHeroSaveData> GetHiredHeroesForSave()
    {
        List<HiredHeroSaveData> saveList = new List<HiredHeroSaveData>();
        foreach (var heroData in hiredHeroes)
        {
            saveList.Add(new HiredHeroSaveData(heroData));
        }
        return saveList;
    }

    public void ApplyHiredHeroesFromSave(List<HiredHeroSaveData> saveList)
    {
        hiredHeroes.Clear();
        foreach (var saveData in saveList)
        {
            HiredHeroData heroData = saveData.CreateHiredHeroData(heroInfoDataList);
            if (heroData != null)
            {
                hiredHeroes.Add(heroData);
            }
        }
    }
}