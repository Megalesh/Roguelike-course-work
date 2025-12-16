using UnityEngine;
using System.Collections.Generic;
using Ares;

public class TavernManager : MonoBehaviour
{
    public HeroPool heroPool;
    public SavedTeamData savedTeamData;
    public int heroesInTavern = 5;

    private List<Actor> currentTavernHeroes = new List<Actor>();

    public static TavernManager Instance { get; private set; }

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

    public void RefreshTavernHeroes()
    {
        currentTavernHeroes.Clear();

        if (heroPool == null || heroPool.availableHeroes.Length == 0)
        {
            return;
        }

        List<Actor> availableHeroes = new List<Actor>(heroPool.availableHeroes);

        for (int i = 0; i < heroesInTavern && availableHeroes.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, availableHeroes.Count);
            currentTavernHeroes.Add(availableHeroes[randomIndex]);
            availableHeroes.RemoveAt(randomIndex);
        }

        TavernUI.Instance?.RefreshTavernDisplay();
    }

    public bool HireHero(Actor hero)
    {
        if (HiredHeroManager.Instance.hiredHeroes.Count >= savedTeamData.MaxTeamSize)
        {
            return false;
        }

        HiredHeroData hiredHeroData = HiredHeroManager.Instance.HireHero(hero);
        if (hiredHeroData == null)
        {
            return false;
        }

        if (currentTavernHeroes.Contains(hero))
        {
            currentTavernHeroes.Remove(hero);
            TavernUI.Instance?.RefreshTavernDisplay();
        }

        HiredHeroesUI hiredUI = FindObjectOfType<HiredHeroesUI>();
        if (hiredUI != null)
        {
            hiredUI.RefreshTeamDisplay();
        }
        SaveManager.Instance.SaveGame();
        return true;
    }

    public void FireHero(Actor hero)
    {
        savedTeamData.FireHero(hero);

        HiredHeroesUI hiredUI = FindObjectOfType<HiredHeroesUI>();
        if (hiredUI != null)
        {
            hiredUI.RefreshTeamDisplay();
        }
        SaveManager.Instance.SaveGame();
    }

    public List<Actor> GetTavernHeroes() => currentTavernHeroes;
    public List<Actor> GetHiredHeroes() => savedTeamData.GetHiredActors(heroPool);
}