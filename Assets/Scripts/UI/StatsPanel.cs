using Ares;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UI;


public class StatsPanel : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI health;
    [SerializeField] private TextMeshProUGUI stress;
    [SerializeField] private TextMeshProUGUI damage;
    [SerializeField] private TextMeshProUGUI defence;
    [SerializeField] private TextMeshProUGUI speed;
    [SerializeField] private TextMeshProUGUI crit;

    private void Start()
    {
        if (PartyManager.Instance != null)
        {
            PartyManager.Instance.OnActiveCharacterChanged += OnActiveCharacterChanged;


            if (PartyManager.Instance.ActiveCharacter != null)
            {
                UpdateStatUI(PartyManager.Instance.ActiveCharacter);
            }
        }
    }

    private void OnDestroy()
    {
        if (PartyManager.Instance != null)
        {
            PartyManager.Instance.OnActiveCharacterChanged -= OnActiveCharacterChanged;
        }
    }

    private void OnActiveCharacterChanged(Actor activeActor)
    {
        UpdateStatUI(activeActor);
    }

    public void UpdateStatUI(Actor actor)
    {
        if (actor == null) return;
        actor.Stats.TryGetValue("Attack", out Stat damageStat);
        actor.Stats.TryGetValue("Defense", out Stat defenceStat);
        actor.Stats.TryGetValue("Speed", out Stat speedStat);
        actor.Stats.TryGetValue("Crit", out Stat critStat);

        health.text = "Health:\n" + actor.HP + "/" + actor.MaxHP;
        stress.text = "Stress:\n" + actor.Stress + "/" + actor.MaxStress;
        damage.text = "Damage:\n" + damageStat.Value.ToString();
        defence.text = "Defence:\n" + defenceStat.Value.ToString();
        speed.text = "Speed:\n" + speedStat.Value.ToString();
        crit.text = "Crit:\n" + critStat.Value.ToString() + "%";
    }
}