using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;
using Ares; 

public class MentorUI : MonoBehaviour
{
    [Header("Hero Info")]
    public Image heroIconImage;
    public TextMeshProUGUI heroNameText;

    [Header("Skills Container")]
    public Transform skillsParent;
    public GameObject skillSlotPrefab;

    public static MentorUI Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        if (gameObject.activeSelf) gameObject.SetActive(false);
    }

    public void UpdateMentorDisplay(HiredHeroData hero)
    {
        if (hero == null)
        {
            this.gameObject.SetActive(true);
            heroIconImage.gameObject.SetActive(false);
            heroNameText.text = "Select hero";
            ClearSkillSlots();
            return;
        }

        heroIconImage.gameObject.SetActive(true);
        heroIconImage.sprite = hero.heroIcon;
        heroNameText.text = hero.heroName;

        UpdateSkillSlots(hero);
    }

    public void OnCloseButtonClick()
    {
        this.gameObject?.SetActive(false);
    }

    private void UpdateSkillSlots(HiredHeroData hero)
    {
        ClearSkillSlots();

        HeroInfoData heroInfo = FindHeroInfoData(hero.baseActorPrefab);
        if (heroInfo == null || heroInfo.allPossibleSkills == null) return;

        foreach (AbilityData skillData in heroInfo.allPossibleSkills)
        {
            GameObject slotGO = Instantiate(skillSlotPrefab, skillsParent);
            MentorSkillSlotUI slotScript = slotGO.GetComponent<MentorSkillSlotUI>();
            if (slotScript != null)
            {
                slotScript.Initialize(hero, skillData);
            }
        }
    }

    private void ClearSkillSlots()
    {
        foreach (Transform child in skillsParent)
        {
            Destroy(child.gameObject);
        }
    }

    private HeroInfoData FindHeroInfoData(Actor actor)
    {
        foreach (HeroInfoData info in HiredHeroManager.Instance.heroInfoDataList)
        {
            if (info.baseActor == actor)
            {
                return info;
            }
        }
        return null;
    }
}