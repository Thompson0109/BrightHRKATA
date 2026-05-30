namespace CheckoutKata;

public class Checkout : ICheckout
{

    //acting as our mock data respositaries
    private readonly Dictionary<string, int> _rules; 
    private readonly Dictionary<string, int> _items = new();

    public Checkout(Dictionary<string, int> pricingRules)
    {
        _rules = pricingRules; 
    }

    public void Scan(string item)
    {
        _items[item] = _items.GetValueOrDefault(item) + 1;
    }

    public int GetTotalPrice()
    {
        int total = 0; 
        foreach (var (sku,count) in _items)
            total += count * _rules[sku];
        return total;
    }

    // Checkout ctor with injected pricing rules

    //Scan Methods. 

    //GetTotalPrice
}