using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Ares;
using TMPro;

public class TavernUI : MonoBehaviour
{
    public GameObject tavernWindow;
    public GameObject tavernHeroIconPrefab;
    public Transform tavernContent;

    public float maxHP; 
    public float attack;
    public float defense;
    public float speed;
    public float crit;

    public static TavernUI Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        if (tavernWindow != null) tavernWindow.SetActive(false);
    }

    private void Start()
    {
        TavernManager.Instance.RefreshTavernHeroes();
    }

    public void OnCloseButtonClick()
    {
        tavernWindow.SetActive(false);
    }

    public void RefreshTavernDisplay()
    {
        ClearPanel(tavernContent);
        foreach (Actor hero in TavernManager.Instance.GetTavernHeroes())
        {
            GameObject iconGO = Instantiate(tavernHeroIconPrefab, tavernContent);
            SetupHeroIcon(iconGO, hero, true);
        }
    }

    private void ClearPanel(Transform content)
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }
    private void SetupHeroIcon(GameObject iconGO, Actor hero, bool isHireButton)
    {
        Image iconImage = iconGO.GetComponent<Image>();
        TextMeshProUGUI statsText = iconGO.GetComponentInChildren<TextMeshProUGUI>();
        Button button = iconGO.GetComponent<Button>();

        Actor tempActor = UnityEngine.Object.Instantiate(hero);
        maxHP = tempActor.HP;
        tempActor.Stats.TryGetValue("Attack", out Stat attackStat);
        attack = attackStat?.Value ?? 0;
        tempActor.Stats.TryGetValue("Defense", out Stat defenseStat);
        defense = defenseStat?.Value ?? 0;
        tempActor.Stats.TryGetValue("Speed", out Stat speedStat);
        speed = speedStat?.Value ?? 0;
        tempActor.Stats.TryGetValue("Crit", out Stat critStat);
        crit = critStat?.Value ?? 0;
        UnityEngine.Object.DestroyImmediate(tempActor.gameObject);

        if (iconImage != null && hero.Icon != null)
        {
            iconImage.sprite = hero.Icon;
        }
        if (statsText != null)
        {
            statsText.text = $"HP: {maxHP}, ATK: {attack}, DEF: {defense}, SPD: {speed}, CRIT: {crit}" ;
        }
        if (button != null)
        {
            if (isHireButton)
            {
                button.onClick.AddListener(() => HireHero(hero));
            }
        }
    }

    private void HireHero(Actor hero)
    {
        TavernManager.Instance.HireHero(hero);
    }
}