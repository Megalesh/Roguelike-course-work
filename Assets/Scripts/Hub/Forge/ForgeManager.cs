using UnityEngine;
using Ares;

public class ForgeManager : MonoBehaviour
{
    public static ForgeManager Instance { get; private set; }

    [Header("UI")]
    public GameObject forgeWindow;

    [Header("Currently Forging")]
    public HiredHeroData currentForgeHero;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OpenForgeWindow()
    {
        if (forgeWindow != null)
        {
            forgeWindow.SetActive(true);
            UpdateForgeUI();
        }
    }

    public void CloseForgeWindow()
    {
        if (forgeWindow != null)
        {
            forgeWindow.SetActive(false);
        }
    }
    public void SetHeroForForge(HiredHeroData hero)
    {
        if (forgeWindow.activeInHierarchy)
        {
            currentForgeHero = hero;
            UpdateForgeUI();
        }
    }

    private void UpdateForgeUI()
    {
        ForgeUI.Instance?.UpdateForgeDisplay(currentForgeHero);
    }
}