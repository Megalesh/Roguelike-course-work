using UnityEngine;

[CreateAssetMenu(fileName = "HubResources", menuName = "Ares/Hub Resources")]
public class HubResources : ScriptableObject
{
    public int steel = 0;
    public int leather = 0;
    public int money = 0;
    public int scrolls = 0; 

    public void AddSteel(int amount) => steel += amount;
    public void AddLeather(int amount) => leather += amount;
    public void AddMoney(int amount) => money += amount;
    public void AddScrolls(int amount) => scrolls += amount;

    public bool CanAffordSteel(int amount) => steel >= amount;
    public bool CanAffordLeather(int amount) => leather >= amount;
    public bool CanAffordMoney(int amount) => money >= amount;
    public bool CanAffordScrolls(int amount) => scrolls >= amount;

    public void SpendSteel(int amount) { if (CanAffordSteel(amount)) steel -= amount; }
    public void SpendLeather(int amount) { if (CanAffordLeather(amount)) leather -= amount; }
    public void SpendMoney(int amount) { if (CanAffordMoney(amount)) money -= amount; }
    public void SpendScrolls(int amount) { if (CanAffordScrolls(amount)) scrolls -= amount; }
}