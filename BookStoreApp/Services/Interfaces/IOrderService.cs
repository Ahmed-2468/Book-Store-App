using BookStoreApp.Dtos.Common;
using BookStoreApp.Dtos.Orders;


namespace BookStoreApp.Services.Interfaces;

public interface IOrderService
{
    Task<OrderDetailsDto> CheckoutAsync(string userId, CheckoutDto dto, string lang);
    Task<PagedResult<OrderSummaryDto>> GetMyOrdersAsync(string userId, OrderQueryParams p);
    Task<OrderDetailsDto> GetByIdAsync(string userId, int orderId, string lang);
    Task<OrderDetailsDto> CancelAsync(string userId, int orderId, string lang);

    // Admin
    Task<PagedResult<OrderSummaryDto>> GetAllOrdersAsync(OrderQueryParams p);
    Task<OrderDetailsDto> UpdateStatusAsync(int orderId, UpdateOrderStatusDto dto, string lang);
}