using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ForgeUI : MonoBehaviour
{
    [Header("Hero Info")]
    public TextMeshProUGUI heroNameText;
    public Image heroIcon;
    public TextMeshProUGUI heroAttackText;
    public TextMeshProUGUI heroDefenseText;

    [Header("Upgrade Cost Settings")]
    public int baseWeaponCost = 10;
    public int baseArmorCost = 10;
    public float costMultiplierPerLevel = 1.2f;

    [Header("Upgrade Buttons")]
    public GameObject upgradeWeaponButton;
    public GameObject upgradeArmorButton;

    public TextMeshProUGUI weaponCostText;
    public TextMeshProUGUI armorCostText;

    public static ForgeUI Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        if (gameObject.activeSelf) gameObject.SetActive(false);
    }

    public void OnCloseButtonClick()
    {
        this.gameObject.SetActive(false);
    }

    public void UpdateForgeDisplay(HiredHeroData hero)
    {
        if (hero == null)
        {
            heroNameText.text = "No Hero Selected";
            heroAttackText.text = "ATK: 0";
            heroDefenseText.text = "DEF: 0";
            upgradeWeaponButton.GetComponent<Button>().interactable = false;
            upgradeArmorButton.GetComponent<Button>().interactable = false;
            return;
        }

        heroNameText.text = hero.heroName;
        heroIcon.sprite = hero.heroIcon;
        heroAttackText.text = "ATK: " + hero.savedAttack;
        heroDefenseText.text = "DEF: " + hero.savedDefense;

        int weaponCost = Mathf.RoundToInt(baseWeaponCost * Mathf.Pow(costMultiplierPerLevel, hero.weaponUpgradeLevel));
        int armorCost = Mathf.RoundToInt(baseArmorCost * Mathf.Pow(costMultiplierPerLevel, hero.armorUpgradeLevel));

        weaponCostText.text = "Cost: " + weaponCost + " Steel";
        armorCostText.text = "Cost: " + armorCost + " Leather";
        upgradeWeaponButton.GetComponentInChildren<TextMeshProUGUI>().text = "Upgrade weapon";
        upgradeArmorButton.GetComponentInChildren<TextMeshProUGUI>().text = "Upgrade armor";

        bool canUpgradeWeapon = HubResourcesManager.Instance.GetResources().CanAffordSteel(weaponCost);
        bool canUpgradeArmor = HubResourcesManager.Instance.GetResources().CanAffordLeather(armorCost);

        upgradeWeaponButton.GetComponent<Button>().interactable = canUpgradeWeapon;
        upgradeArmorButton.GetComponent<Button>().interactable = canUpgradeArmor;
    }

    public void OnUpgradeWeaponClicked()
    {
        if (ForgeManager.Instance.currentForgeHero != null)
        {
            HiredHeroData hero = ForgeManager.Instance.currentForgeHero;

            int currentWeaponLevel = hero.weaponUpgradeLevel;
            int cost = Mathf.RoundToInt(baseWeaponCost * Mathf.Pow(costMultiplierPerLevel, currentWeaponLevel));

            HubResources resources = HubResourcesManager.Instance.GetResources();
            if (resources.CanAffordSteel(cost))
            {
                resources.SpendSteel(cost);

                hero.weaponUpgradeLevel++;

                int attackIncrease = 1;
                hero.savedAttack += attackIncrease;

                UpdateForgeDisplay(hero);
                HiredHeroesUI hiredUI = FindObjectOfType<HiredHeroesUI>();
                hiredUI?.RefreshTeamDisplay();
                SaveManager.Instance.SaveGame();
            }
        }
    }

    public void OnUpgradeArmorClicked()
    {
        if (ForgeManager.Instance.currentForgeHero != null)
        {
            HiredHeroData hero = ForgeManager.Instance.currentForgeHero;

            int currentArmorLevel = hero.armorUpgradeLevel;
            int cost = Mathf.RoundToInt(baseArmorCost * Mathf.Pow(costMultiplierPerLevel, currentArmorLevel));

            HubResources resources = HubResourcesManager.Instance.GetResources();
            if (resources.CanAffordLeather(cost))
            {
                resources.SpendLeather(cost);

                hero.armorUpgradeLevel++;
                int defenseIncrease = 1;
                hero.savedDefense += defenseIncrease;

                UpdateForgeDisplay(hero);
                HiredHeroesUI hiredUI = FindObjectOfType<HiredHeroesUI>();
                hiredUI?.RefreshTeamDisplay();
                SaveManager.Instance.SaveGame();
            }
        }
    }
}