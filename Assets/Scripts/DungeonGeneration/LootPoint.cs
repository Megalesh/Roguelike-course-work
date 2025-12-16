using Ares;
using System.Collections.Generic;
using UnityEngine;

public class LootPoint : MonoBehaviour
{
    [Header("Настройки")]
    public LootTable lootTable;
    public KeyCode interactKey = KeyCode.E;

    private List<InventorySlot> generatedLoot = new List<InventorySlot>();
    private bool lootClaimed = false;
    private List<Actor> playerActors = new List<Actor>();
    private List<Player> playerControllers = new List<Player>();
    private List<Rigidbody2D> playerRigidbodies = new List<Rigidbody2D>();
    private List<PlayerVisual> playerVisuals = new List<PlayerVisual>();

    private void Start()
    {
        GameObject team = GameObject.Find("Team");
        foreach (Transform child in team.transform)
        {
            Actor actor = child.GetComponent<Actor>();
            if (actor != null)
            {
                playerActors.Add(actor);
                playerControllers.Add(actor.GetComponent<Player>());
                playerRigidbodies.Add(actor.GetComponent<Rigidbody2D>());
                playerVisuals.Add(actor.GetComponentInChildren<PlayerVisual>());
            }
        }
        GenerateLoot();
    }

    private void GenerateLoot()
    {
        generatedLoot.Clear();

        if (lootTable == null || lootTable.possibleLoot == null || lootTable.possibleLoot.Count == 0)
        {
            return;
        }

        List<LootTable.LootEntry> eligibleEntries = new List<LootTable.LootEntry>();
        foreach (var entry in lootTable.possibleLoot)
        {
            if (entry?.item == null) continue;
            if (entry.dropChance > 0f)
            {
                eligibleEntries.Add(entry);
            }
        }

        if (eligibleEntries.Count == 0)
        {
            return;
        }

        int min = Mathf.Max(1, lootTable.minItems);
        int max = Mathf.Max(min, lootTable.maxItems);
        max = Mathf.Min(max, eligibleEntries.Count);

        min = Mathf.Min(min, max);


        List<LootTable.LootEntry> selectedEntries = new List<LootTable.LootEntry>();

        List<LootTable.LootEntry> remainingForGuaranteed = new List<LootTable.LootEntry>(eligibleEntries);

        int attempts = 0;
        int maxAttempts = min * 10 + 20;

        while (selectedEntries.Count < min && remainingForGuaranteed.Count > 0 && attempts < maxAttempts)
        {
            attempts++;

            float totalWeight = 0f;
            foreach (var e in remainingForGuaranteed)
                totalWeight += e.dropChance;

            if (totalWeight <= 0f) break;

            float roll = Random.Range(0f, totalWeight);
            LootTable.LootEntry chosen = null;
            foreach (var e in remainingForGuaranteed)
            {
                roll -= e.dropChance;
                if (roll <= 0f)
                {
                    chosen = e;
                    break;
                }
            }

            if (chosen != null)
            {
                selectedEntries.Add(chosen);
                remainingForGuaranteed.Remove(chosen);
            }
        }

        List<LootTable.LootEntry> remainingForOptional = new List<LootTable.LootEntry>(eligibleEntries);
        foreach (var sel in selectedEntries)
            remainingForOptional.Remove(sel);

        for (int i = 0; i < remainingForOptional.Count; i++)
        {
            int j = Random.Range(i, remainingForOptional.Count);
            var temp = remainingForOptional[i];
            remainingForOptional[i] = remainingForOptional[j];
            remainingForOptional[j] = temp;
        }

        foreach (var entry in remainingForOptional)
        {
            if (selectedEntries.Count >= max) break;

            if (Random.value <= entry.dropChance)
            {
                selectedEntries.Add(entry);
            }
        }

        foreach (var entry in selectedEntries)
        {
            int count = Random.Range(entry.minCount, entry.maxCount + 1);
            generatedLoot.Add(new InventorySlot { item = entry.item, count = count });
        }

        if (generatedLoot.Count == 0)
        {
            var fallback = eligibleEntries[Random.Range(0, eligibleEntries.Count)];
            int count = Random.Range(fallback.minCount, fallback.maxCount + 1);
            generatedLoot.Add(new InventorySlot { item = fallback.item, count = count });
        }
    }

    private int playerCount = 0;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerCount++;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerCount--;
            if (playerCount < 0) playerCount = 0;
        }
    }

    private void Update()
    {
        if (lootClaimed) return;

        bool playerInZone = (playerCount > 0);

        if (playerInZone && Input.GetKeyDown(interactKey))
        {
            ShowLootWindow();
        }
    }

    private void ShowLootWindow()
    {
        if (lootClaimed) return;
        LootWindowManager.ShowLootStatic(generatedLoot, TakeAllLoot);
        for (int i = 0; i < playerControllers.Count; i++)
        {
            playerControllers[i].LockMovement();

            playerVisuals[i].ForceStopRunning();

            if (playerRigidbodies[i] != null)
            {
                playerRigidbodies[i].velocity = Vector2.zero;
                playerRigidbodies[i].isKinematic = true;
            }
        }
    }

    public void TakeAllLoot()
    {
        if (lootClaimed)
        {
            return;
        }

        var inventory = FindObjectOfType<Inventory>();

        foreach (var slot in generatedLoot)
        {
            if (slot.item != null && slot.count > 0)
            {
                inventory.AddItem(slot.item, slot.count);
            }
        }
        LootWindowManager.Instance.gameObject.SetActive(false);

        lootClaimed = true;

        for (int i = 0; i < playerControllers.Count; i++)
        {
            playerControllers[i].UnlockMovement();

            if (playerRigidbodies[i] != null)
                playerRigidbodies[i].isKinematic = false;
        }
    }
}