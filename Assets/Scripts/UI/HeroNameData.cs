using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "HeroNameData", menuName = "Ares/Hero Name Data")]
public class HeroNameData : ScriptableObject
{
    public List<string> names = new List<string>();

    public string GenerateRandomName()
    {
        if (names.Count == 0) return "Безымянный";
        return names[Random.Range(0, names.Count)];
    }
}