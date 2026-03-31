using GildedRoseKata.Models;

namespace GildedRoseKata.Strategies;

public class NormalItemStrategy : ItemStrategyBase
{
    public override void Update(Item item)
    {
        DecreaseQuality(item);
        DecreaseSellIn(item);

        if (item.SellIn < 0)
        {
            DecreaseQuality(item);
        }
    }
}