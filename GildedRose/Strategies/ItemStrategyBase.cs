using GildedRoseKata.Models;

namespace GildedRoseKata.Strategies;

public abstract class ItemStrategyBase : IItemStrategy
{
    public abstract void Update(Item item);

    protected void DecreaseSellIn(Item item)
    {
        item.SellIn = item.SellIn - 1;
    }

    protected void DecreaseQuality(Item item, int amount = 1)
    {
        var decreasedQuality = item.Quality - amount;
        item.Quality = decreasedQuality >= 0 ? decreasedQuality : 0;
    }

    protected void IncreaseQuality(Item item, int amount = 1)
    {
        var increasedQuality = item.Quality + amount;
        item.Quality = increasedQuality <= 50 ? increasedQuality : 50;
    }

    protected void ResetQuality(Item item)
    {
        item.Quality = 0;
    }
}