using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EventType
{
    None,
    Obstacle,
    Loot,
    Trap,
    Enemy
}

public class EventPoint : MonoBehaviour
{
    public GameObject spawnPrefab;
    public EventType eventType;

    internal void InitializeEnemyEvent(GameObject enemyEventPrefab)
    {
        GameObject eventObj = spawnPrefab;
        GameObject spawnedBattleTrigger = Instantiate(enemyEventPrefab, spawnPrefab.transform.position, Quaternion.identity);
        BattleTrigger triggerInstance = spawnedBattleTrigger.GetComponent<BattleTrigger>();
        triggerInstance.triggerInstance = spawnedBattleTrigger;
    }

    internal void InitializeLootEvent(GameObject lootEventPrefab)
    {
        GameObject eventObj = spawnPrefab;
        GameObject spawnedLootPoint = Instantiate(lootEventPrefab, spawnPrefab.transform.position, Quaternion.identity);

    }

    internal void InitializeNoEvent()
    {
        GameObject eventObj = spawnPrefab;
    }

    internal void InitializeObstacleEvent(GameObject obstacleEventPrefab)
    {
        GameObject eventObj = spawnPrefab;
        GameObject spawnedObstaclePoint = Instantiate(obstacleEventPrefab, spawnPrefab.transform.position, Quaternion.identity);
    }

    internal void InitializeTrapEvent(GameObject trapEventPrefab)
    {
        GameObject eventObj = spawnPrefab;
        GameObject spawnedTrap = Instantiate(trapEventPrefab, spawnPrefab.transform.position + Vector3.down * 0.7f, Quaternion.identity);
    }
}
