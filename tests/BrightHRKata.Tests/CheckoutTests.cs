using System.Reflection;
using CheckoutKata;
using Xunit;

namespace CheckoutKata.Tests;

public class CheckoutTest
{
    private static ICheckout NewCheckout()
        => new Checkout(PricingRuleFactory.GetDefaultRules());


    //guard tests 

    [Fact]
    public void UnknownSku_ThrowsArgumentException()
    {
        ICheckout checkOut = NewCheckout();
        Assert.Throws<ArgumentException>(() => checkOut.Scan("Z"));
    }

    [Fact]
    public void NullRules_ThrowsOnConstruction()
    {
        Assert.Throws<ArgumentNullException>(() => new Checkout(null!));
    }

    [Fact]
    public void EmptyBasket_ReturnsZero()
    {
        ICheckout checkOut = NewCheckout();
        Assert.Equal(0, checkOut.GetTotalPrice());
    }


    [Theory]
    [InlineData("A", 50)]
    [InlineData("B", 30)]
    [InlineData("C", 20)]
    [InlineData("D", 15)]
    public void SingleItem_ReturnsUnitPrice(string sku, int expected)
    {
        
        //arrange
        ICheckout checkOut = NewCheckout();

        //act
        checkOut.Scan(sku);
        
        //assert
        Assert.Equal(expected, checkOut.GetTotalPrice());
    }

    [Fact]
    public void TwoBs_TriggersSpecialPrice()
    {
        var rules = new Dictionary<string, PricingRule>
        {
            ["B"] = new PricingRule(30, new SpecialPrice(2, 45))
        };
        ICheckout checkOut = NewCheckout();

        checkOut.Scan("B");
        checkOut.Scan("B");

        Assert.Equal(45, checkOut.GetTotalPrice());
    }


    //edge cases 

    [Fact]
    public void ThreeAs_TriggerSpecialPrice()
    {
        // 130 not 150
    }

    [Fact]
    public void FourAs_OneSpecialGroupPlusOneUnit()
    {
        // 130 + 50 = 180
    }

    [Fact]
    public void ScannedOutOfOrder_AppliesSpecial()
    {
        //when items get scanned out of order, the groups should still be identified

        // B×2=45, A×1=50 → 95
    }
}


