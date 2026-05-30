namespace CheckoutKata;

public static class PricingRuleFactory
{
    // the kata mentions how the pricing will change frequently.
    //therefore, a pricing factory will ensure we have a single source of truth for both the application and unit tests
    public static Dictionary<string, PricingRule> GetDefaultRules() => new()
    {
        ["A"] = new PricingRule(50, new SpecialPrice(3, 130)),
        ["B"] = new PricingRule(30, new SpecialPrice(2, 45)),
        ["C"] = new PricingRule(20),
        ["D"] = new PricingRule(15),
    };
}