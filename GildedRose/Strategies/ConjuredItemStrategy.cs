using GildedRoseKata.Models;

namespace GildedRoseKata.Strategies;

public class ConjuredItemStrategy : ItemStrategyBase
{
    public override void Update(Item item)
    {
        DecreaseQuality(item, 2);
        DecreaseSellIn(item);

        if (item.SellIn < 0)
        {
            DecreaseQuality(item, 2);
        }
    }
}