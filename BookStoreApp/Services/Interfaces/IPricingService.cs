using BookStoreApp.Dtos.Cart;
using BookStoreApp.Models;

namespace BookStoreApp.Services.Interfaces;

// UnitPriceOverride: The final unit price (if there is an offer); if null, we use the regular price.
public record PricedLine(Book Book, int Quantity, decimal? UnitPriceOverride = null);

public record FlashPrice(int FlashSaleId, decimal SalePrice, int Remaining, DateTime EndAt);

public record LinePrice(decimal UnitPrice, decimal RegularPrice, int? FlashSaleId);

public interface IPricingService
{
    decimal GetUnitPrice(Book book);            // The regular price (after discount)
    Task<IReadOnlyDictionary<int, FlashPrice>> GetActiveFlashPricesAsync(IEnumerable<int> bookIds);
    LinePrice ResolveLine(Book book, int quantity, IReadOnlyDictionary<int, FlashPrice> flash);
    bool IsCouponValid(Coupon coupon);
    CartSummaryDto Calculate(IReadOnlyCollection<PricedLine> lines, Coupon? coupon);
}