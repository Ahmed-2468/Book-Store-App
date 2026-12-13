using BookStoreApp.Dtos.Common;
using BookStoreApp.Dtos.Orders;

using BookStoreApp.Exceptions;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;

namespace BookStoreApp.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _uow;
    private readonly IPricingService _pricing;
    private readonly UserManager<AppUser> _users;

    public OrderService(IUnitOfWork uow, IPricingService pricing, UserManager<AppUser> users)
    {
        _uow = uow;
        _pricing = pricing;
        _users = users;
    }

    // ======================= Checkout =======================
    public async Task<OrderDetailsDto> CheckoutAsync(string userId, CheckoutDto dto, string lang)
    {
        if (!string.Equals(dto.PaymentMethod, "CashOnDelivery", StringComparison.OrdinalIgnoreCase))
            throw new BadRequestException("Only Cash on Delivery is available right now");

        var cart = await _uow.Carts.GetByUserIdAsync(userId);
        if (cart is null || cart.Items.Count == 0)
            throw new BadRequestException("Your cart is empty");

        var user = await _users.FindByIdAsync(userId)
                   ?? throw new NotFoundException("User not found");

        var address = (string.IsNullOrWhiteSpace(dto.Address) ? user.Address : dto.Address)?.Trim();
        if (string.IsNullOrWhiteSpace(address))
            throw new BadRequestException("Shipping address is required. Add it to your profile or send it with the order");

        // Coupon: If it expires after being added to the card, we will stop and let the user see the new price.
        Coupon? coupon = null;
        if (!string.IsNullOrEmpty(cart.CouponCode))
        {
            coupon = await _uow.Coupons.GetByCodeAsync(cart.CouponCode);
            if (coupon is null || !_pricing.IsCouponValid(coupon))
                throw new BadRequestException("The discount code in your cart is no longer valid. Please remove it and try again");
        }

        // The prices (including current offers) are from PricingService, the same as what the user saw on the card.
        var flash = await _pricing.GetActiveFlashPricesAsync(cart.Items.Select(i => i.BookId));
        var priced = cart.Items
            .Select(i => (Item: i, Price: _pricing.ResolveLine(i.Book, i.Quantity, flash)))
            .ToList();

        var lines = priced.Select(p => new PricedLine(p.Item.Book, p.Item.Quantity, p.Price.UnitPrice)).ToList();
        var summary = _pricing.Calculate(lines, coupon);

        var order = new Order
        {
            UserId = userId,
            Status = OrderStatus.InProgress,
            ShippingAddress = address,
            CouponCode = summary.CouponCode,
            Subtotal = summary.Subtotal,
            DiscountAmount = summary.Discount,
            ShippingCost = summary.Shipping,
            Tax = summary.Tax,
            Total = summary.Total,
            Payment = new Payment { Method = "CashOnDelivery", Status = PaymentStatus.Pending }
        };

        foreach (var p in priced)
        {
            order.Items.Add(new OrderItem
            {
                BookId = p.Item.BookId,
                Quantity = p.Item.Quantity,
                UnitPrice = p.Price.UnitPrice,            // price after discount (or flash sale)
                FlashSaleId = p.Price.FlashSaleId
            });
        }

        await _uow.BeginTransactionAsync();
        try
        {
            // 1) Stock discount (each book in an atomic sentence)
            foreach (var item in cart.Items)
            {
                if (!await _uow.Books.TryDecreaseStockAsync(item.BookId, item.Quantity))
                    throw new BadRequestException(
                        $"'{BookTitle(item.Book, lang)}' is out of stock or has fewer copies than you requested");
            }

            // Discounting the quantity of the offer (atomic): If the offer is finished at this moment, we stop
            foreach (var p in priced.Where(x => x.Price.FlashSaleId.HasValue))
            {
                if (!await _uow.FlashSales.TryIncreaseSoldAsync(p.Price.FlashSaleId!.Value, p.Item.Quantity))
                    throw new BadRequestException(
                        $"The flash sale on '{BookTitle(p.Item.Book, lang)}' has just ended or sold out. " +
                        "Please review your cart, the price may have changed");
            }

            // 2) Using the coupon (if it reaches the maximum limit at that moment, it will fail)
            if (coupon is not null && !await _uow.Coupons.TryIncrementUsageAsync(coupon.Id))
                throw new BadRequestException("This discount code is no longer available");

            // 3) Save the order and empty the card
            order.OrderNumber = await GenerateOrderNumberAsync();
            await _uow.Orders.AddAsync(order);

            _uow.Carts.RemoveItems(cart.Items);
            cart.CouponCode = null;

            await _uow.SaveChangesAsync();
            await _uow.CommitAsync();
        }
        catch
        {
            await _uow.RollbackAsync();
            throw;
        }

        return await GetByIdAsync(userId, order.Id, lang);
    }

    // ======================= Read =======================
    public async Task<PagedResult<OrderSummaryDto>> GetMyOrdersAsync(string userId, OrderQueryParams p)
    {
        var (page, size) = Normalize(p);
        var (items, total) = await _uow.Orders.GetPagedAsync(userId, p.Status, page, size);
        return new PagedResult<OrderSummaryDto>(items.Select(ToSummaryDto).ToList(), total, page, size);
    }

    public async Task<OrderDetailsDto> GetByIdAsync(string userId, int orderId, string lang)
    {
        var order = await _uow.Orders.GetDetailsAsync(orderId, userId)
                    ?? throw new NotFoundException("Order not found");
        return ToDetailsDto(order, lang);
    }

    // ======================= Cancel =======================
    public async Task<OrderDetailsDto> CancelAsync(string userId, int orderId, string lang)
    {
        var order = await _uow.Orders.GetDetailsAsync(orderId, userId)
                    ?? throw new NotFoundException("Order not found");

        await CancelInternalAsync(order);
        return ToDetailsDto(order, lang);
    }

    // ======================= Admin =======================
    public async Task<PagedResult<OrderSummaryDto>> GetAllOrdersAsync(OrderQueryParams p)
    {
        var (page, size) = Normalize(p);
        var (items, total) = await _uow.Orders.GetPagedAsync(null, p.Status, page, size);
        return new PagedResult<OrderSummaryDto>(items.Select(ToSummaryDto).ToList(), total, page, size);
    }

    public async Task<OrderDetailsDto> UpdateStatusAsync(int orderId, UpdateOrderStatusDto dto, string lang)
    {
        var order = await _uow.Orders.GetDetailsAsync(orderId)
                    ?? throw new NotFoundException("Order not found");

        if (order.Status != OrderStatus.InProgress)
            throw new BadRequestException("Only orders in progress can change status");

        switch (dto.Status)
        {
            case OrderStatus.Canceled:
                await CancelInternalAsync(order);
                break;

            case OrderStatus.Completed:
                order.Status = OrderStatus.Completed;
                // Cash on delivery: Delivery = Payment received
                if (order.Payment is { Status: PaymentStatus.Pending })
                    order.Payment.Status = PaymentStatus.Succeeded;
                await _uow.SaveChangesAsync();
                break;

            default:
                throw new BadRequestException("Status must be Completed or Canceled");
        }

        return ToDetailsDto(order, lang);
    }

    // ======================= Helpers =======================
    private async Task CancelInternalAsync(Order order)
    {
        if (order.Status != OrderStatus.InProgress)
            throw new BadRequestException("Only orders in progress can be canceled");

        await _uow.BeginTransactionAsync();
        try
        {
            // return the stock to the books
            foreach (var item in order.Items)
                await _uow.Books.IncreaseStockAsync(item.BookId, item.Quantity);

            foreach (var item in order.Items.Where(i => i.FlashSaleId.HasValue))
                await _uow.FlashSales.DecreaseSoldAsync(item.FlashSaleId!.Value, item.Quantity);

            // return the coupon usage
            if (!string.IsNullOrEmpty(order.CouponCode))
            {
                var coupon = await _uow.Coupons.GetByCodeAsync(order.CouponCode);
                if (coupon is not null) await _uow.Coupons.DecrementUsageAsync(coupon.Id);
            }

            order.Status = OrderStatus.Canceled;
            if (order.Payment is { Status: PaymentStatus.Succeeded })
                order.Payment.Status = PaymentStatus.Refunded;

            await _uow.SaveChangesAsync();
            await _uow.CommitAsync();
        }
        catch
        {
            await _uow.RollbackAsync();
            throw;
        }
    }

    private async Task<string> GenerateOrderNumberAsync()
    {
        for (var i = 0; i < 5; i++)
        {
            var number = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();   //  #123456
            if (!await _uow.Orders.OrderNumberExistsAsync(number)) return number;
        }
        throw new InvalidOperationException("Could not generate a unique order number");
    }

    private static (int Page, int Size) Normalize(OrderQueryParams p) =>
        (Math.Max(1, p.Page), Math.Clamp(p.PageSize, 1, 50));

    private static string BookTitle(Book b, string lang) =>
        (b.Translations.FirstOrDefault(t => t.Lang == lang) ?? b.Translations.FirstOrDefault())?.Title ?? "";

    private static OrderSummaryDto ToSummaryDto(Order o) =>
        new(o.Id, o.OrderNumber, o.Status, o.CreatedAt, o.ShippingAddress, o.Total,
            o.Items.Sum(i => i.Quantity),
            o.User is null ? null : $"{o.User.FirstName} {o.User.LastName}");

    private static OrderDetailsDto ToDetailsDto(Order o, string lang)
    {
        var items = o.Items.Select(i => new OrderItemDto(
            i.BookId, BookTitle(i.Book, lang), i.Book.Author, i.Book.ImageUrl,
            i.UnitPrice, i.Quantity, i.UnitPrice * i.Quantity)).ToList();

        return new OrderDetailsDto(
            o.Id, o.OrderNumber, o.Status, o.CreatedAt, o.ShippingAddress, items,
            o.Subtotal, o.DiscountAmount, o.ShippingCost, o.Tax, o.Total, o.CouponCode,
            o.Payment?.Method ?? "", o.Payment?.Status ?? PaymentStatus.Pending,
            o.Status == OrderStatus.InProgress);
    }
}