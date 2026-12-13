using System.ComponentModel.DataAnnotations;

namespace BookStoreApp.Dtos.Cart;

public class AddToCartDto
{
    [Range(1, int.MaxValue)] public int BookId { get; set; }
    [Range(1, 99)] public int Quantity { get; set; } = 1;
}

public class UpdateCartItemDto
{
    [Range(1, 99)] public int Quantity { get; set; }
}

public class ApplyCouponDto
{
    [Required, MaxLength(30)] public string Code { get; set; } = default!;
}

public record CartItemDto(
    int Id, int BookId, string Title, string Author, string Description,
    string ImageUrl, string Asin, decimal UnitPrice, int Quantity, decimal LineTotal,
    bool FreeShipping, int AvailableStock, bool IsAvailable,
    decimal RegularPrice, bool FlashSaleApplied);

public record CartSummaryDto(
    int ItemsCount, decimal Subtotal, decimal Discount, decimal Shipping,
    decimal Tax, decimal Total, string? CouponCode);

public record CartDto(IReadOnlyList<CartItemDto> Items, CartSummaryDto Summary);