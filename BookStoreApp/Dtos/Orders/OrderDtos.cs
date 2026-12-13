using System.ComponentModel.DataAnnotations;
using BookStoreApp.Models;

namespace BookStoreApp.Dtos.Orders;

public class CheckoutDto
{
    [MaxLength(300)] public string? Address { get; set; }          // if null, use the default address from the user profile
    [Required] public string PaymentMethod { get; set; } = "CashOnDelivery";
}

public class OrderQueryParams
{
    public OrderStatus? Status { get; set; }        // InProgress | Completed | Canceled
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class UpdateOrderStatusDto
{
    public OrderStatus Status { get; set; }
}

public record OrderSummaryDto(
    int Id, string OrderNumber, OrderStatus Status, DateTime CreatedAt,
    string Address, decimal Total, int ItemsCount, string? CustomerName);

public record OrderItemDto(
    int BookId, string Title, string Author, string ImageUrl,
    decimal UnitPrice, int Quantity, decimal LineTotal);

public record OrderDetailsDto(
    int Id, string OrderNumber, OrderStatus Status, DateTime CreatedAt, string Address,
    IReadOnlyList<OrderItemDto> Items,
    decimal Subtotal, decimal Discount, decimal Shipping, decimal Tax, decimal Total,
    string? CouponCode, string PaymentMethod, PaymentStatus PaymentStatus, bool CanCancel);