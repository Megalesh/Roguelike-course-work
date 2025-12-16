using Ares;
using UnityEngine;

public class TrapController : MonoBehaviour
{
    private bool isPlayerInDisarmZone = false;
    private bool hasDealtDamage = false;
    private bool isDisarmed = false;
    private int damageAmount = 3;
    private StatsPanel statsPanel;

    public void Start()
    {
        statsPanel = GameObject.Find("StatsPanel").GetComponent<StatsPanel>();
    }

    public void OnPlayerEnterZone(TrapZone.ZoneType zone)
    {
        if (zone == TrapZone.ZoneType.Damage)
        {
            DealDamage();
        }
        else if (zone == TrapZone.ZoneType.Disarm)
        {
            isPlayerInDisarmZone = true;
        }
    }

    public void OnPlayerExitZone(TrapZone.ZoneType zone)
    {
        if (zone == TrapZone.ZoneType.Disarm)
        {
            isPlayerInDisarmZone = false;
        }
    }

    private void Update()
    {
        if (isPlayerInDisarmZone && !hasDealtDamage && !isDisarmed && Input.GetKeyDown(KeyCode.E))
        {
            Disarm();
        }
    }

    private void DealDamage()
    {
        if (hasDealtDamage || isDisarmed) return;
        hasDealtDamage = true;
        
        Actor activeCharacter = PartyManager.Instance.ActiveCharacter;

        if (activeCharacter != null)
        {
            activeCharacter.TakeDamage(damageAmount);
        }

        statsPanel.UpdateStatUI(activeCharacter);
    }

    private void Disarm()
    {
        isDisarmed = true;
    }
}