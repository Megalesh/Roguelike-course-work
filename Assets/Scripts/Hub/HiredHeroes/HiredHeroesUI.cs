using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Ares; 
using TMPro;

public class HiredHeroesUI : MonoBehaviour
{
    public GameObject heroIconPrefab;
    public Transform teamContent;
    public TextMeshProUGUI heroCount;
    public SavedTeamData teamData;

    private void Start()
    {
        RefreshTeamDisplay();
    }

    public void RefreshTeamDisplay()
    {
        ClearPanel(teamContent);
        List<HiredHeroData> hiredHeroDataList = HiredHeroManager.Instance.GetHiredHeroDataList();
        foreach (HiredHeroData heroData in hiredHeroDataList)
        {
            GameObject iconGO = Instantiate(heroIconPrefab, teamContent);
            HiredHeroIcon iconScript = iconGO.GetComponent<HiredHeroIcon>();
            if (iconScript != null)
            {
                iconScript.Initialize(heroData);
            }
        }
        heroCount.text = HiredHeroManager.Instance.hiredHeroes.Count + "/" + teamData.MaxTeamSize;
    }

    private void ClearPanel(Transform content)
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }
}