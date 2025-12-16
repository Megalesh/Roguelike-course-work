using UnityEngine;
using Ares;
using Ares.Examples;
using System.Collections.Generic;

public class BattleTrigger : MonoBehaviour
{
    [Header("Battle Setup")]
    [SerializeField] private BattleRules battleRules;
    [SerializeField] private BattleManagerTemplate battleManager;

    private List<Actor> playerActors;
    public List<GameObject> enemyTeams;
    private List<Actor> enemyActors;

    private List<Player> playerControllers;
    private List<Rigidbody2D> playerRigidbodies;
    private List<PlayerVisual> playerVisuals;

    public GameObject triggerInstance { get; set; }
    private bool battleTriggered = false;

    private void Start()
    {
        playerActors = new List<Actor>();
        enemyActors = new List<Actor>();
        playerControllers = new List<Player>();
        playerRigidbodies = new List<Rigidbody2D>();
        playerVisuals = new List<PlayerVisual>();
        enemyTeams = new List<GameObject>();

        battleManager = GameObject.Find("BattleManager").GetComponent<BattleManagerTemplate>();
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

        GameObject[] loadedTeams = Resources.LoadAll<GameObject>("Prefabs/EnemyGroups");
        enemyTeams = new List<GameObject>(loadedTeams);
        Debug.Log(enemyTeams.Count);

        int randomIndex = Random.Range(0, enemyTeams.Count);
        GameObject enemyTeamPrefab = enemyTeams[randomIndex];

        GameObject enemyTeam = Instantiate(enemyTeamPrefab, new Vector3 (triggerInstance.transform.position.x + 9, triggerInstance.transform.position.y), Quaternion.identity);

        foreach (Transform enemy in enemyTeam.transform)
        {
            Actor enemyActor = enemy.GetComponent<Actor>();
            if (enemyActor != null) Debug.Log(enemyActor.name);
            enemyActors.Add(enemyActor);
        }
        SetEnemyActors(enemyActors);
    }

    public void SetEnemyActors(List<Actor> enemies)
    {
        enemyActors = enemies;
        foreach (Actor actor in enemyActors)
        {
            actor.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!battleTriggered)
        {
            StartBattle();
        }
    }

    private void StartBattle()
    {
        battleTriggered = true;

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

        foreach (Actor enemy in enemyActors)
        {
            enemy.gameObject.SetActive(true);
        }

        battleManager.SetupBattleWithEnemies(playerActors, enemyActors);
        battleManager.StartBattle();

        battleManager.battle.OnBattleEnd.AddListener(OnBattleEnd);
    }

    private void OnBattleEnd(Battle.EndReason endReason)
    {
        if (endReason == Battle.EndReason.WinLoseConditionMet)
        {
            for (int i = 0; i < playerControllers.Count; i++)
            {
                playerControllers[i].UnlockMovement();

                if (playerRigidbodies[i] != null)
                    playerRigidbodies[i].isKinematic = false;
            }

            foreach (Actor enemy in enemyActors)
            {
                enemy.gameObject.SetActive(false);
            }

            gameObject.SetActive(false);
        }
    }
}