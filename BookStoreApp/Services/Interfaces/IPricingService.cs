using BookStoreApp.Dtos.Cart;
using BookStoreApp.Models;

namespace BookStoreApp.Services.Interfaces;

public record PricedLine(Book Book, int Quantity);

public interface IPricingService
{
    decimal GetUnitPrice(Book book);                                   // price after discount
    bool IsCouponValid(Coupon coupon);
    CartSummaryDto Calculate(IReadOnlyCollection<PricedLine> lines, Coupon? coupon);
}