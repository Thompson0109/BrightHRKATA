namespace CheckoutKata;

public class Checkout : ICheckout
{
    private readonly Dictionary<string, PricingRule> _rules; 
    private readonly Dictionary<string, int> _items = new();

    public Checkout(Dictionary<string, PricingRule> pricingRules)
    {
        _rules = pricingRules ?? throw new ArgumentNullException(nameof(pricingRules));
    }

    public void Scan(string item)
    {
        if (!_rules.ContainsKey(item))
            throw new ArgumentException($"Unknown SKU: '{item}'", nameof(item));

        _items[item] = _items.GetValueOrDefault(item) + 1;
    }

    public int GetTotalPrice()
    {
        int total = 0;
        foreach (var (sku, count) in _items)
        {
            var rule = _rules[sku];

            if (rule.Special is not null)
            {
                //dynamic based on calculated group vals and remainders
                int groups    = count / rule.Special.Quantity;
                int remainder = count % rule.Special.Quantity;

                //adds the group price + remainders unit price
                total += (groups * rule.Special.Price) + (remainder * rule.UnitPrice);
            }
            else
            {
                //if no groups foudn then add cost of units
                total += count * rule.UnitPrice;
            }
        }

     return total;
    }
}