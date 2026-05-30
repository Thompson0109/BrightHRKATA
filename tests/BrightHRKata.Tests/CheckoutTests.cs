using System.Reflection;
using CheckoutKata;
using Xunit;

namespace CheckoutKata.Tests;

public class CheckoutTest
{
    [Fact]
    public void SingleItem_ReturnsUnitPrice()
    {
        // Arrange 
        var rules  = new Dictionary<string,int> {["A"] = 50};
        ICheckout checkOut = new Checkout(rules);

        //act
        checkOut.Scan("A");
        
        //assert
        Assert.Equal(50, checkOut.GetTotalPrice());
    }
}
