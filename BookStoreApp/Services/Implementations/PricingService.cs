using BookStoreApp.Dtos.Cart;
    using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using BookStoreApp.Services.Interfaces;
using BookStoreApp.Settings.Pricing;
using Microsoft.Extensions.Options;

namespace BookStoreApp.Services.Implementations;

public class PricingService : IPricingService
{
    private readonly PricingSettings _settings; 
    private readonly IUnitOfWork _uow;

    public PricingService(IOptions<PricingSettings> options, IUnitOfWork uow)
    {
        _settings = options.Value;
        _uow = uow;
    }

    public decimal GetUnitPrice(Book book) =>
        Math.Round(book.Price * (1 - book.DiscountPercent / 100m), 2);

    public async Task<IReadOnlyDictionary<int, FlashPrice>> GetActiveFlashPricesAsync(IEnumerable<int> bookIds)
    {
        var ids = bookIds.Distinct().ToList();
        if (ids.Count == 0) return new Dictionary<int, FlashPrice>();

        var sales = await _uow.FlashSales.GetActiveByBookIdsAsync(ids);

        // One offer per book is allowed, and if there are other offers, we will take the cheapest one.
        return sales.GroupBy(s => s.BookId).ToDictionary(
            g => g.Key,
            g =>
            {
                var s = g.OrderBy(x => x.SalePrice).First();
                return new FlashPrice(s.Id, s.SalePrice, s.StockLimit - s.Sold, s.EndAt);
            });
    }

    public LinePrice ResolveLine(Book book, int quantity, IReadOnlyDictionary<int, FlashPrice> flash)
    {
        var regular = GetUnitPrice(book);

        if (flash.TryGetValue(book.Id, out var f) && quantity <= f.Remaining && f.SalePrice < regular)
            return new LinePrice(f.SalePrice, regular, f.FlashSaleId);

        return new LinePrice(regular, regular, null);
    }

    public bool IsCouponValid(Coupon c) =>
        c.IsActive
        && (c.ExpiresAt is null || c.ExpiresAt > DateTime.UtcNow)
        && (c.MaxUses is null || c.UsedCount < c.MaxUses);

    public CartSummaryDto Calculate(IReadOnlyCollection<PricedLine> lines, Coupon? coupon)
    {
        var subtotal = lines.Sum(l => (l.UnitPriceOverride ?? GetUnitPrice(l.Book)) * l.Quantity);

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