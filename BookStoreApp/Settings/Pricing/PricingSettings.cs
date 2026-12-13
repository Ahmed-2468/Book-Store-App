namespace BookStoreApp.Settings.Pricing;

public class PricingSettings
{
    public decimal TaxRate { get; set; } = 0.05m;          // 5%
    public decimal ShippingFlatRate { get; set; } = 5m;    // Free Shipping
}