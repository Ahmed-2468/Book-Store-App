using BookStoreApp.Dtos.Cart;
using BookStoreApp.Models;
using BookStoreApp.Services.Interfaces;
using BookStoreApp.Settings.Pricing;
using Microsoft.Extensions.Options;

namespace BookStoreApp.Services.Implementations;

public class PricingService : IPricingService
{
    private readonly PricingSettings _settings;
    public PricingService(IOptions<PricingSettings> options) => _settings = options.Value;

    // لاحقًا: هنا هنراعي الـ Flash Sale الشغال
    public decimal GetUnitPrice(Book book) =>
        Math.Round(book.Price * (1 - book.DiscountPercent / 100m), 2);

    public bool IsCouponValid(Coupon c) =>
        c.IsActive
        && (c.ExpiresAt is null || c.ExpiresAt > DateTime.UtcNow)
        && (c.MaxUses is null || c.UsedCount < c.MaxUses);

    public CartSummaryDto Calculate(IReadOnlyCollection<PricedLine> lines, Coupon? coupon)
    {
        var subtotal = lines.Sum(l => GetUnitPrice(l.Book) * l.Quantity);

        var discount = coupon is not null && IsCouponValid(coupon)
            ? Math.Round(subtotal * coupon.DiscountPercentage / 100m, 2)
            : 0m;

        var shipping = lines.Any(l => !l.Book.FreeShipping) ? _settings.ShippingFlatRate : 0m;
        var tax = Math.Round((subtotal - discount) * _settings.TaxRate, 2);
        var total = subtotal - discount + shipping + tax;

        return new CartSummaryDto(
            lines.Sum(l => l.Quantity), subtotal, discount, shipping, tax, total,
            discount > 0 ? coupon!.Code : null);
    }
}