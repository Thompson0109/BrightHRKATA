using System.Reflection;
using CheckoutKata;
using Xunit;

namespace CheckoutKata.Tests;

public class CheckoutTest
{
    [Theory]
    [InlineData("A", 50)]
    [InlineData("B", 30)]
    [InlineData("C", 20)]
    [InlineData("D", 15)]
    public void SingleItem_ReturnsUnitPrice(string sku, int expected)
    {
        // Arrange 
            var rules = new Dictionary<string, int>
        { ["A"]=50, ["B"]=30, ["C"]=20, ["D"]=15 };

        ICheckout checkOut = new Checkout(rules);

        //act
        checkOut.Scan(sku);
        
        //assert
        Assert.Equal(expected, checkOut.GetTotalPrice());
    }
    
}
