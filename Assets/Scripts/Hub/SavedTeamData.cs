using UnityEngine;
using System.Collections.Generic;
using Ares;

[CreateAssetMenu(fileName = "SavedTeamData", menuName = "Ares/Saved Team Data")]
public class SavedTeamData : ScriptableObject
{
    [SerializeField] private List<string> hiredHeroNames = new List<string>();
    public int MaxTeamSize = 12;

    public List<string> GetHiredHeroNames() => new List<string>(hiredHeroNames);

    public void HireHero(Actor hero)
    {
        if (hiredHeroNames.Count < MaxTeamSize)
        {
            hiredHeroNames.Add(hero.name);
            SaveManager.Instance.SaveGame();
        }
    }

    public void FireHero(Actor hero)
    {
        if (hiredHeroNames.Contains(hero.name))
        {
            hiredHeroNames.Remove(hero.name);
            SaveManager.Instance.SaveGame();
        }
    }

    public bool IsHeroInTeam(Actor hero)
    {
        return hiredHeroNames.Contains(hero.name);
    }

    public List<Actor> GetHiredActors(HeroPool heroPool)
    {
        List<Actor> hiredActors = new List<Actor>();
        foreach (string name in hiredHeroNames)
        {
            Actor actor = System.Array.Find(heroPool.availableHeroes, h => h.name == name);
            if (actor != null)
            {
                hiredActors.Add(actor);
            }
            else
            {
                hiredHeroNames.Remove(name);
            }
        }
        return hiredActors;
    }
}