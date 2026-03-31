using GildedRoseKata.Models;
using GildedRoseKata.Strategies;

namespace GildedRoseKata.Factories;

public class ItemStrategyFactory
{
    private const string AgedBrieItemName = "Aged Brie";
    private const string SulfurasItemName = "Sulfuras, Hand of Ragnaros";
    private const string BackstagePassItemName = "Backstage passes to a TAFKAL80ETC concert";
    private const string ConjuredItemName = "Conjured Mana Cake";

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

        if (item.Name == ConjuredItemName)
        {
            return new ConjuredItemStrategy();
        }

        return new NormalItemStrategy();
    }
}