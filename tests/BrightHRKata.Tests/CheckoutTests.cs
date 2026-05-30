using System.Reflection;
using CheckoutKata;
using Xunit;

namespace CheckoutKata.Tests;

public class CheckoutTest
{
    private static Dictionary<string, PricingRule> SimpleRules() => new()
    {
    ["A"] = new PricingRule(50),
    ["B"] = new PricingRule(30),
    ["C"] = new PricingRule(20),
    ["D"] = new PricingRule(15),
    };

    [Theory]
    [InlineData("A", 50)]
    [InlineData("B", 30)]
    [InlineData("C", 20)]
    [InlineData("D", 15)]
    public void SingleItem_ReturnsUnitPrice(string sku, int expected)
    {
        
        //arrange
        ICheckout checkOut = new Checkout(SimpleRules());

        //act
        checkOut.Scan(sku);
        
        //assert
        Assert.Equal(expected, checkOut.GetTotalPrice());
    }
    
}
