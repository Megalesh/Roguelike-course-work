using Ares;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Настройки")]
    public ItemData shovelItem;
    public float hpCostPercent = 0.1f;

    private bool playerInZone = false;
    private bool isDestroyed = false;
    private int playerCount = 0;
    private StatsPanel statsPanel;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerCount++;
            playerInZone = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerCount--;
            if (playerCount <= 0) playerInZone = false;
        }
    }

    private void Update()
    {
        if (playerInZone && !isDestroyed && Input.GetKeyDown(KeyCode.E))
        {
            OpenWindow();
        }
    }

    private void Start()
    {
        statsPanel = GameObject.Find("StatsPanel").GetComponent<StatsPanel>();
    }

    private void OpenWindow()
    {
        if (isDestroyed) return;

        if (ObstacleWindowManager.Instance == null)
        {
            Debug.LogError("[Obstacle] ObstacleWindowManager.Instance is NULL!");
            return;
        }

        var inventory = FindObjectOfType<Inventory>();
        bool hasShovel = inventory != null && inventory.GetItemCount(shovelItem) > 0;

        List<Actor> party = GetPartyMembers();
        bool canAffordHP = party.Count > 0;

        ObstacleWindowManager.Instance.Show(this, hasShovel, canAffordHP);
        Debug.Log("[Obstacle] Window opened via static instance");
    }

    public void DestroyWithShovel()
    {
        if (isDestroyed) return;

        var inventory = FindObjectOfType<Inventory>();
        if (inventory != null && inventory.GetItemCount(shovelItem) > 0)
        {
            inventory.AddItem(shovelItem, -1);
            DestroyObstacle();
        }
        else
        {
            Debug.LogWarning("Shovel not available!");
            ObstacleWindowManager.Instance.Hide();
        }
    }

    public void DestroyWithHP()
    {
        if (isDestroyed) return;

        List<Actor> party = GetPartyMembers();
        bool canDestroy = true;

        foreach (var actor in party)
        {
            float cost = actor.HP * hpCostPercent;
            if (actor.HP <= cost)
            {
                canDestroy = false;
                break;
            }
        }

        if (canDestroy)
        {
            foreach (var actor in party)
            {
                float cost = actor.HP * hpCostPercent;
                actor.TakeDamage((int)cost);
                statsPanel.UpdateStatUI(actor);
            }
            DestroyObstacle();
        }
        else
        {
            Debug.Log("Not enough HP to destroy obstacle!");
            ObstacleWindowManager.Instance.Hide();
        }
    }

    private void DestroyObstacle()
    {
        isDestroyed = true;
        ObstacleWindowManager.Instance.Hide();

        gameObject.SetActive(false);
    }

    private List<Actor> GetPartyMembers()
    {
        var partyManager = FindObjectOfType<PartyManager>();
        return partyManager.GetActors();
    }
}