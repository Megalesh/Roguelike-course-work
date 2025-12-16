using System;

[Serializable]
public class ResourceData
{
    public int steel;
    public int leather;
    public int money;
    public int scrolls;

    public ResourceData(int steel, int leather, int money, int scrolls)
    {
        this.steel = steel;
        this.leather = leather;
        this.money = money;
        this.scrolls = scrolls;
    }
}