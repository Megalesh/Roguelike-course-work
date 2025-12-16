using Ares;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HiredHeroIcon : MonoBehaviour, IPointerClickHandler
{
    public Image heroIconImage;
    public TextMeshProUGUI heroNameText;

    private HiredHeroData heroData;
    private float lastClickTime = 0f;
    private static float doubleClickTime = 0.3f;

    public void Initialize(HiredHeroData data)
    {
        heroData = data;
        if (heroIconImage != null && data.heroIcon != null)
            heroIconImage.sprite = data.heroIcon;
        if (heroNameText != null)
            heroNameText.text = data.heroName;
    }

    public void OnHeroIconClicked()
    {
        if (Time.time - lastClickTime < doubleClickTime)
        {
            OpenHeroInfoWindow();
        }
        lastClickTime = Time.time;
    }

    public void OnPointerClick(PointerEventData eventData)
    {

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            ForgeManager.Instance.SetHeroForForge(heroData);
            MentorManager.Instance.SetHeroForMentor(heroData);
            TeamSelectionUI.Instance.ReceiveHeroForSelection(heroData);
            eventData.Use();
        }
        else if (eventData.button == PointerEventData.InputButton.Left)
        {
            OpenHeroInfoWindow();
        }
    }

    private void OpenHeroInfoWindow()
    {
        GameObject windowPrefab = Resources.Load<GameObject>("Prefabs/Hub/HeroInfoPanel");
        if (windowPrefab != null)
        {
            GameObject window = Instantiate(windowPrefab, transform.root);
            HeroInfoWindow windowScript = window.GetComponent<HeroInfoWindow>();
            windowScript.Initialize(heroData);
        }
    }
}