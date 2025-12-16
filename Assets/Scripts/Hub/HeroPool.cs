using UnityEngine;
using Ares;

[CreateAssetMenu(fileName = "HeroPool", menuName = "Ares/Hero Pool")]
public class HeroPool : ScriptableObject
{
    public Actor[] availableHeroes;
}