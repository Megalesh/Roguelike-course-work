/* A basic template for a manager script to set up and manage
 * a battle. It is entirely possible to split this script
 * up into multiple ones, seperating battle and actor creation, UI, etc.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ares.Examples
{
    public class BattleManagerTemplate : MonoBehaviour
    {
        [SerializeField, Header("Battle")] BattleRules rules; // The rules and settings that the battle will adhere to.
        [SerializeField] Actor[] heroes;
        [SerializeField] Actor[] enemies;
        [SerializeField] Button[] buttons;
        [SerializeField] private TextMeshProUGUI health;
        [SerializeField] private TextMeshProUGUI stress;
        [SerializeField] private TextMeshProUGUI damage;
        [SerializeField] private TextMeshProUGUI defence;
        [SerializeField] private TextMeshProUGUI speed;
        [SerializeField] private TextMeshProUGUI crit;
        [SerializeField] private Image heroIcon;

        public event Action<bool> OnAnyBattleEnd;

        public Battle battle { get; private set; } // A reference to the actual Battle object

        public void SetupBattleWithEnemies(List<Actor> heroes, List<Actor> enemies)
        {
            battle = new Battle(rules);

            BattleGroup heroGroup = battle.AddGroup("Heroes");
            BattleGroup enemyGroup = battle.AddGroup("Enemies");

            foreach (Actor hero in heroes)
            {
                heroGroup.AddActor(hero, true);
            }

            foreach (Actor enemy in enemies)
            {
                enemyGroup.AddActor(enemy, true);
            }

            heroGroup.OnDefeat.AddListener(() => EndBattle(false));
            enemyGroup.OnDefeat.AddListener(() => EndBattle(true));

            SetupBattleEvents();
        }

        public void StartBattle()
        {
            battle.Start(true);
        }

        private void SetupBattleEvents()
        {
            battle.OnActorNeedsActionInput.AddListener(ShowActionInput);
            battle.OnActorNeedsSingleTargetInput.AddListener(ShowTargetInput);
            battle.OnActorNeedsActorsTargetInput.AddListener(ShowTargetInput);
            battle.OnActorNeedsGroupTargetInput.AddListener(ShowTargetInput);
            battle.OnActorHasGivenAllNeededInput.AddListener(HideInput);
            battle.OnBattleEnd.AddListener(OnBattleEnd);
        }

        void Awake()
        {
            // Spawn all dynamic actors and set up their Actor* components here.
        }

        void Start()
        {
            // Set up battle

            // Set up the required battle delegates and events

            // Set up groups and win conditions

            // Add all actors to their respective groups

            // Start the battle and get it initialized

            // If we'd started the battle with `progressAutomatically = false`, we could wait a while here to open menus etc.
            // before manually progressing to the first round by calling `battle.ProgressBattle()`.
        }

        void ShowActionInput(Actor actor, ActionInput actionInput)
        {
            List<AbilityData> allowedDataList = actor.allowedAbilitiesForMission;

            List<Ability> filteredValidAbilities = new List<Ability>();
            if (allowedDataList != null && allowedDataList.Count > 0)
            {
                foreach (Ability validAbility in actionInput.ValidAbilities)
                {
                    if (allowedDataList.Contains(validAbility.Data))
                    {
                        filteredValidAbilities.Add(validAbility);
                    }
                }
            }

            for (int i = 0; i < filteredValidAbilities.Count; i++)
            {
                Ability ability = filteredValidAbilities[i]; 

                if (i < buttons.Length)
                {
                    buttons[i].GetComponent<Image>().sprite = ability.Data.Icon;

                    Ability capturedAbility = ability;
                    buttons[i].onClick.AddListener(() => actionInput.AbilitySelectCallback(capturedAbility));
                }
                else
                {
                    Debug.LogWarning($"Not enough UI buttons for all valid abilities of {actor.DisplayName}");
                    break; 
                }
            }

            actor.Stats.TryGetValue("Attack", out Stat damageStat);
            actor.Stats.TryGetValue("Defense", out Stat defenceStat);
            actor.Stats.TryGetValue("Speed", out Stat speedStat);
            actor.Stats.TryGetValue("Crit", out Stat critStat);

            health.text = "Health:\n" + actor.HP + "/" + actor.MaxHP;
            stress.text = "Stress:\n" + actor.Stress + "/" + actor.MaxStress;
            damage.text = "Damage:\n" + damageStat?.Value.ToString() ?? "N/A";
            defence.text = "Defence:\n" + defenceStat?.Value.ToString() ?? "N/A";
            speed.text = "Speed:\n" + speedStat?.Value.ToString() ?? "N/A";
            crit.text = "Crit:\n" + critStat?.Value.ToString() ?? "N/A" + "%";
            heroIcon.sprite = actor.Icon;
        }

        void ShowItemInput(Actor actor, StackedItem[] items, ActionInput actionInput)
        {
            // Set up and show the UI for selecting an item for the current actor to use.
            // When a target is selected, call `actionInput.ItemSelectCallback(chosenItem)`
        }

        void ShowTargetInput(Actor actor, TargetInputSingleActor targetInput)
        {
            // Set up and show the UI for selecting the chosen action's target actor.
            // When a target is selected, call `actionInput.TargetSelectCallback(chosenActor)`.
            // This callback will return a `success` bool.

            List<SpriteRenderer> targetSprites = new List<SpriteRenderer>();

            for (int i = 0; i < targetInput.ValidTargets.Length; i++)
            {
                Actor target = targetInput.ValidTargets[i];

                SpriteRenderer targetSprite = target.GetComponentInChildren<SpriteRenderer>();

                if (targetSprite != null)
                {
                    AddTargetClickHandler(targetSprite, target, targetInput);
                    targetSprites.Add(targetSprite);
                }
            }
        }

        void AddTargetClickHandler(SpriteRenderer targetSprite, Actor target, TargetInputSingleActor targetInput)
        {
            Collider2D collider = targetSprite.GetComponent<Collider2D>();
            if (collider == null)
            {
                collider = targetSprite.gameObject.AddComponent<BoxCollider2D>();
            }

            TargetSelector selector = targetSprite.gameObject.AddComponent<TargetSelector>();
            selector.Initialize(target, targetInput);
        }

        public class TargetSelector : MonoBehaviour
        {
            private Actor target;
            private TargetInputSingleActor targetInput;

            public void Initialize(Actor actor, TargetInputSingleActor input)
            {
                target = actor;
                targetInput = input;
            }

            void OnMouseDown()
            {
                if (targetInput.TargetSelectCallback(target))
                {
                    TargetSelector[] selectors = FindObjectsOfType<TargetSelector>();
                    foreach (TargetSelector selector in selectors)
                    {
                        Destroy(selector);
                    }
                }
            }
        }

        void ShowTargetInput(Actor actor, TargetInputNumActors targetInput)
        {
            // Set up and show the UI for selecting the chosen action's target actors.
            // When a target is selected, call `actionInput.TargetSelectCallback(chosenActors)`.
            // This callback will return a `success` bool.
        }

        void ShowTargetInput(Actor actor, TargetInputGroup targetInput)
        {
            // Set up and show the UI for selecting the chosen action's target group.
            // When a target is selected, call `actionInput.TargetSelectCallback(chosenBattleGroup)`.
            // This callback will return a `success` bool.
        }

        void HideInput(Actor actor)
        {
            // Hide the UI now that the actor has received all needed input.
        }

        void EndBattle(bool playerWon)
        {
            // A win condition has been met; end the battle.
            battle.EndBattle(Battle.EndReason.WinLoseConditionMet);

            ClearEnemies();

            OnAnyBattleEnd.Invoke(playerWon);
            if (playerWon)
            {
                Debug.Log("Player Won!");
            }
            else
            {
                Debug.Log("Player Lost!");
            }
        }

        void ClearEnemies()
        {
            if (battle.Groups.Count > 1)
            {
                Debug.Log("Clearing Enemies Started");
                BattleGroup enemyGroup = battle.Groups[1];

                foreach (Actor enemy in enemyGroup.Actors)
                {
                    enemy.gameObject.SetActive(false);

                    Collider collider = enemy.GetComponentInChildren<Collider>();
                    if (collider) Destroy(collider);

                    Renderer renderer = enemy.GetComponentInChildren<Renderer>();
                    if (renderer) renderer.enabled = false;
                }
            }
        }

        void OnBattleEnd(Battle.EndReason endReason)
        {
            if (endReason == Battle.EndReason.OutOfTurns)
            {
                // Show tie screen or determine winner
            }
        }
    }
}