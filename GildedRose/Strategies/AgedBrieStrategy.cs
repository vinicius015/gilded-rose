using GildedRoseKata.Models;

namespace GildedRoseKata.Strategies;

public class AgedBrieStrategy : ItemStrategyBase
{
    public override void Update(Item item)
    {
        IncreaseQuality(item);
        DecreaseSellIn(item);

        if (item.SellIn < 0)
        {
            IncreaseQuality(item);
        }
    }
}