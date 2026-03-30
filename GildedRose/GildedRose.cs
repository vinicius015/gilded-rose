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

            if (!isAgedBrie
                && !isBackstage
                && item.Quality > 0
                && !isSulfuras)
            {

                item.Quality = item.Quality - 1;
            }
            else
            {
                if (item.Quality < 50)
                {
                    item.Quality = item.Quality + 1;

                    if (isBackstage)
                    {
                        if (item.SellIn < 11
                            && item.Quality < 50)
                        {
                            item.Quality = item.Quality + 1;
                        }

                        if (item.SellIn < 6
                            && item.Quality < 50)
                        {
                            item.Quality = item.Quality + 1;
                        }

                    }

                }
            }

            if (!isSulfuras)
            {
                item.SellIn = item.SellIn - 1;
            }

            if (item.SellIn < 0)
            {
                if (!isAgedBrie)
                {
                    if (!isBackstage)
                    {
                        if (item.Quality > 0 && !isSulfuras)
                        {
                            item.Quality = item.Quality - 1;
                        }
                    }
                    else
                    {
                        item.Quality = item.Quality - item.Quality;
                    }
                }
                else
                {
                    if (item.Quality < 50)
                    {
                        item.Quality = item.Quality + 1;
                    }
                }
            }
        }
    }
}