namespace CheckoutKata;

public class PricingRule
{
    public int UnitPrice { get; }
    public SpecialPrice? Special { get; }

    public PricingRule(int unitPrice, SpecialPrice? special = null)
    {
        UnitPrice = unitPrice;
        Special   = special;
    }
}