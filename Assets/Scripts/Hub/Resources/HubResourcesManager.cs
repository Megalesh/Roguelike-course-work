using UnityEngine;

public class HubResourcesManager : MonoBehaviour
{
    public HubResources resources; 

    public static HubResourcesManager Instance { get; private set; }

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

    public ResourceData GetResourceDataForSave()
    {
        if (resources == null) return new ResourceData(0, 0, 0, 0);
        return new ResourceData(resources.steel, resources.leather, resources.money, resources.scrolls);
    }

    public void ApplyResourceDataFromSave(ResourceData data)
    {
        if (resources == null) return;
        resources.steel = data.steel;
        resources.leather = data.leather;
        resources.money = data.money;
        resources.scrolls = data.scrolls;
    }

    public HubResources GetResources() => resources;
}