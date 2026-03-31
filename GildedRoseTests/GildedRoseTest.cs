using GildedRoseKata;
using System.Collections.Generic;
using Xunit;

namespace GildedRoseTests;

public class GildedRoseTest
{
    private static readonly string CommonItemName = "+5 Dexterity Vest";
    private static readonly string AgedBrieItemName = "Aged Brie";
    private static readonly string SulfurasItemName = "Sulfuras, Hand of Ragnaros";
    private static readonly string ConjuredItemName = "Conjured Mana Cake";

    [Fact]
    public void UpdateQuality_NormalItem_DecreasesQualityByOne()
    {
        IList<Item> Items =
        [
            new() {
                Name = CommonItemName,
                SellIn = 20,
                Quality = 32
            }
        ];
        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(19, Items[0].SellIn);
        Assert.Equal(31, Items[0].Quality);
    }

    [Fact]
    public void UpdateQuality_ExpiredNormalItem_DecreasesQualityByTwo()
    {
        IList<Item> Items =
        [
            new() {
                Name = CommonItemName,
                SellIn = 0,
                Quality = 10
            }
        ];
        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(-1, Items[0].SellIn);
        Assert.Equal(8, Items[0].Quality);
    }

    [Fact]
    public void UpdateQuality_AgedBrieItem_IncreasesQualityByOne()
    {
        IList<Item> Items =
        [
            new() {
                Name = AgedBrieItemName,
                SellIn = 10,
                Quality = 14
            }
        ];
        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(9, Items[0].SellIn);
        Assert.Equal(15, Items[0].Quality);
    }

    [Fact]
    public void UpdateQuality_Sulfuras_DoesNotChangeQualityOrSellIn()
    {
        IList<Item> Items =
        [
            new() {
                Name = SulfurasItemName,
                SellIn = 20,
                Quality = 80
            }
        ];
        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(20, Items[0].SellIn);
        Assert.Equal(80, Items[0].Quality);
    }

    [Fact]
    public void UpdateQuality_ConjuredItem_DecreasesQualityByTwo()
    {
        IList<Item> Items =
        [
            new()
        {
            Name = ConjuredItemName,
            SellIn = 3,
            Quality = 10
        }
        ];

        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(2, Items[0].SellIn);
        Assert.Equal(8, Items[0].Quality);
    }

    [Fact]
    public void UpdateQuality_ExpiredConjuredItem_DecreasesQualityByFour()
    {
        IList<Item> Items =
        [
            new()
        {
            Name = ConjuredItemName,
            SellIn = 0,
            Quality = 10
        }
        ];

        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(-1, Items[0].SellIn);
        Assert.Equal(6, Items[0].Quality);
    }
}