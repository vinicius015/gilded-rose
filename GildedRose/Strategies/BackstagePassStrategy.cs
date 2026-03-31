using GildedRoseKata.Models;

namespace GildedRoseKata.Strategies;

public class BackstagePassStrategy : ItemStrategyBase
{
    public override void Update(Item item)
    {
        IncreaseQuality(item);

        if (item.SellIn < 11)
        {
            IncreaseQuality(item);
        }

        if (item.SellIn < 6)
        {
            IncreaseQuality(item);
        }

        DecreaseSellIn(item);

        if (item.SellIn < 0)
        {
            ResetQuality(item);
        }
    }
}