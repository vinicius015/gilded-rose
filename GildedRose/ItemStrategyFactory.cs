namespace GildedRoseKata;

public class ItemStrategyFactory
{
    private const string AgedBrieItemName = "Aged Brie";
    private const string SulfurasItemName = "Sulfuras, Hand of Ragnaros";
    private const string BackstagePassItemName = "Backstage passes to a TAFKAL80ETC concert";

    public IItemStrategy Create(Item item)
    {
        if (item.Name == AgedBrieItemName)
        {
            return new AgedBrieStrategy();
        }

        if (item.Name == SulfurasItemName)
        {
            return new SulfurasStrategy();
        }

        if (item.Name == BackstagePassItemName)
        {
            return new BackstagePassStrategy();
        }

        return new NormalItemStrategy();
    }
}