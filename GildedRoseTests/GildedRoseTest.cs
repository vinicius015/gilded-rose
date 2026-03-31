using GildedRoseKata;
using GildedRoseKata.Models;
using System.Collections.Generic;
using Xunit;

namespace GildedRoseTests;

public class GildedRoseTest
{
    private static readonly string CommonItemName = "+5 Dexterity Vest";
    private static readonly string AgedBrieItemName = "Aged Brie";
    private static readonly string SulfurasItemName = "Sulfuras, Hand of Ragnaros";
    private static readonly string BackstagePassItemName = "Backstage passes to a TAFKAL80ETC concert";
    private static readonly string ConjuredItemName = "Conjured Mana Cake";

    [Fact]
    public void UpdateQuality_NormalItem_DecreasesQualityByOne()
    {
        IList<Item> Items =
        [
            new()
            {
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
            new()
            {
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
    public void UpdateQuality_NormalItem_QualityNeverGoesBelowZero()
    {
        IList<Item> Items =
        [
            new()
            {
                Name = CommonItemName,
                SellIn = 10,
                Quality = 0
            }
        ];

        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(9, Items[0].SellIn);
        Assert.Equal(0, Items[0].Quality);
    }

    [Fact]
    public void UpdateQuality_AgedBrieItem_IncreasesQualityByOne()
    {
        IList<Item> Items =
        [
            new()
            {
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
    public void UpdateQuality_ExpiredAgedBrieItem_IncreasesQualityByTwo()
    {
        IList<Item> Items =
        [
            new()
            {
                Name = AgedBrieItemName,
                SellIn = 0,
                Quality = 10
            }
        ];

        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(-1, Items[0].SellIn);
        Assert.Equal(12, Items[0].Quality);
    }

    [Fact]
    public void UpdateQuality_AgedBrieItem_QualityNeverExceedsFifty()
    {
        IList<Item> Items =
        [
            new()
            {
                Name = AgedBrieItemName,
                SellIn = 5,
                Quality = 50
            }
        ];

        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(4, Items[0].SellIn);
        Assert.Equal(50, Items[0].Quality);
    }

    [Fact]
    public void UpdateQuality_Sulfuras_DoesNotChangeQualityOrSellIn()
    {
        IList<Item> Items =
        [
            new()
            {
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
    public void UpdateQuality_BackstagePass_IncreasesQualityByTwoWhenSellInIsTenOrLess()
    {
        IList<Item> Items =
        [
            new()
            {
                Name = BackstagePassItemName,
                SellIn = 10,
                Quality = 20
            }
        ];

        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(9, Items[0].SellIn);
        Assert.Equal(22, Items[0].Quality);
    }

    [Fact]
    public void UpdateQuality_BackstagePass_IncreasesQualityByThreeWhenSellInIsFiveOrLess()
    {
        IList<Item> Items =
        [
            new()
            {
                Name = BackstagePassItemName,
                SellIn = 5,
                Quality = 20
            }
        ];

        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(4, Items[0].SellIn);
        Assert.Equal(23, Items[0].Quality);
    }

    [Fact]
    public void UpdateQuality_ExpiredBackstagePass_ResetsQualityToZero()
    {
        IList<Item> Items =
        [
            new()
            {
                Name = BackstagePassItemName,
                SellIn = 0,
                Quality = 20
            }
        ];

        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(-1, Items[0].SellIn);
        Assert.Equal(0, Items[0].Quality);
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

    [Fact]
    public void UpdateQuality_ConjuredItem_QualityNeverGoesBelowZero()
    {
        IList<Item> Items =
        [
            new()
            {
                Name = ConjuredItemName,
                SellIn = 3,
                Quality = 1
            }
        ];

        GildedRose gildedRose = new(Items);

        gildedRose.UpdateQuality();

        Assert.Equal(2, Items[0].SellIn);
        Assert.Equal(0, Items[0].Quality);
    }
}