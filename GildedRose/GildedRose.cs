using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    private static readonly string AgedBrieItemName = "Aged Brie";
    private static readonly string SulfurasItemName = "Sulfuras, Hand of Ragnaros";
    private static readonly string BackstagePassItemName = "Backstage passes to a TAFKAL80ETC concert";

    IList<Item> Items;

    public GildedRose(IList<Item> Items)
    {
        this.Items = Items;
    }

    public void UpdateQuality()
    {
        foreach (var item in Items)
        {
            UpdateItem(item);
        }
    }

    private void UpdateItem(Item item)
    {
        if (item.Name == SulfurasItemName)
        {
            return;
        }

        if (item.Name == AgedBrieItemName)
        {
            UpdateAgedBrie(item);
            return;
        }

        if (item.Name == BackstagePassItemName)
        {
            UpdateBackstagePass(item);
            return;
        }

        UpdateNormalItem(item);
    }

    private void UpdateNormalItem(Item item)
    {
        DecreaseQuality(item);
        DecreaseSellIn(item);

        if (item.SellIn < 0)
        {
            DecreaseQuality(item);
        }
    }

    private void UpdateAgedBrie(Item item)
    {
        IncreaseQuality(item);
        DecreaseSellIn(item);

        if (item.SellIn < 0)
        {
            IncreaseQuality(item);
        }
    }

    private void UpdateBackstagePass(Item item)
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

    private void DecreaseSellIn(Item item)
    {
        item.SellIn = item.SellIn - 1;
    }

    private void DecreaseQuality(Item item, int amount = 1)
    {
        var decreasedQuality = item.Quality - amount;
        item.Quality = decreasedQuality >= 0 ? decreasedQuality : 0;
    }

    private void IncreaseQuality(Item item, int amount = 1)
    {
        var increasedQuality = item.Quality + amount;
        item.Quality = increasedQuality <= 50 ? increasedQuality : 50;
    }

    private void ResetQuality(Item item)
    {
        item.Quality = 0;
    }
}