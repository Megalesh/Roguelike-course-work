using UnityEngine;
using TMPro;

public class HubResourcesUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI steelText;
    public TextMeshProUGUI leatherText;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI scrollsText;

    private void Update()
    {
        HubResources resources = HubResourcesManager.Instance.GetResources();
        if (resources != null)
        {
            steelText.text = resources.steel.ToString();
            leatherText.text = resources.leather.ToString();
            moneyText.text = resources.money.ToString();
            scrollsText.text = resources.scrolls.ToString();
        }
    }
}