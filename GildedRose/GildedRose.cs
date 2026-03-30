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
            var isAgedBrie = item.Name == AgedBrieItemName;
            var isSulfuras = item.Name == SulfurasItemName;
            var isBackstage = item.Name == BackstagePassItemName;

            if (isSulfuras)
            {
                continue;
            }

            if (!isAgedBrie && !isBackstage && !isSulfuras)
            {
                DecreaseQuality(item);
            }
            else
            {
                IncreaseQuality(item);

                if (isBackstage)
                {
                    if (item.SellIn < 11)
                    {
                        IncreaseQuality(item);
                    }

                    if (item.SellIn < 6)
                    {
                        IncreaseQuality(item);
                    }
                }
            }

            if (!isSulfuras)
            {
                item.SellIn = item.SellIn - 1;
            }

            if (item.SellIn < 0)
            {
                if (isAgedBrie)
                {
                    IncreaseQuality(item);
                }
                else if (isBackstage)
                {
                    ResetQuality(item);
                }
                else if (!isSulfuras)
                {
                    DecreaseQuality(item);
                }
            }
        }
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