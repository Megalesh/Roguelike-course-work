using Ares;
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HeroInfoWindow : MonoBehaviour
{
    [Header("UI References")]
    public Image heroIconImage;
    public TextMeshProUGUI heroNameText;
    [SerializeField] private TextMeshProUGUI health;
    [SerializeField] private TextMeshProUGUI damage;
    [SerializeField] private TextMeshProUGUI defence;
    [SerializeField] private TextMeshProUGUI speed;
    [SerializeField] private TextMeshProUGUI crit;

    [Header("Skill Slots")]
    public Transform skillSlotsParent; 
    public GameObject skillSlotPrefab; 

    private HiredHeroData heroData;

    public void Initialize(HiredHeroData data)
    {
        heroData = data;
        UpdateUI();
    }

    public void OnCloseButtonClick()
    {
        this.CloseWindow();
    }

    public void OnDeleteButtonClicked()
    {
        HiredHeroManager.Instance.RemoveHero(heroData);

        HiredHeroesUI hiredHeroesUI = FindObjectOfType<HiredHeroesUI>();
        hiredHeroesUI?.RefreshTeamDisplay();
        SaveManager.Instance.SaveGame();

        CloseWindow();
    }


    private void UpdateUI()
    {
        if (heroData == null) return;

        if (heroIconImage != null && heroData.heroIcon != null)
        {
            heroIconImage.sprite = heroData.heroIcon;
        }
        if (heroNameText != null)
        {
            heroNameText.text = heroData.heroName;
        }
        health.text = "HP:\n" + heroData.savedMaxHP;
        damage.text = "DMG:\n" + heroData.savedAttack;
        defence.text = "DEF:\n" + heroData.savedDefense;
        speed.text = "SPD:\n" + heroData.savedSpeed;
        crit.text = "CRIT:\n" + heroData.savedCrit + "%";

        UpdateSkillSlots();
    }

    private void UpdateSkillSlots()
    {
        foreach (Transform child in skillSlotsParent)
        {
            Destroy(child.gameObject);
        }

        HeroInfoData heroInfo = FindHeroInfoData(heroData.baseActorPrefab);
        if (heroInfo == null || heroInfo.allPossibleSkills == null) return;

        foreach (AbilityData skillData in heroInfo.allPossibleSkills)
        {
            GameObject slotGO = Instantiate(skillSlotPrefab, skillSlotsParent);
            HeroSkillSlotUI slotScript = slotGO.GetComponent<HeroSkillSlotUI>();
            if (slotScript != null)
            {
                slotScript.Initialize(skillData, heroData);
            }
        }
    }
    private HeroInfoData FindHeroInfoData(Actor actor)
    {
        HeroInfoData[] allHeroInfos = Resources.LoadAll<HeroInfoData>("HeroInfoData");
        foreach (HeroInfoData info in allHeroInfos)
        {
            if (info.baseActor == actor)
            {
                return info;
            }
        }
        return null;
    }

    public void CloseWindow()
    {
        Destroy(gameObject);
    }
}