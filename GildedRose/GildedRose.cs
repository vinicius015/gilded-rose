using GildedRoseKata.Factories;
using GildedRoseKata.Models;
using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    private readonly ItemStrategyFactory itemStrategyFactory;

    IList<Item> Items;

    public GildedRose(IList<Item> Items)
    {
        this.Items = Items;
        itemStrategyFactory = new ItemStrategyFactory();
    }

    public void UpdateQuality()
    {
        foreach (var item in Items)
        {
            var strategy = itemStrategyFactory.Create(item);
            strategy.Update(item);
        }
    }
}