using BookStoreApp.Models;

namespace BookStoreApp.Repository.Interfaces;

public interface IOrderRepository : IGenericRepository<Order>
{
    // methods for searching and retrieving orders with pagination and filtering
    Task<(IReadOnlyList<Order> Items, int Total)> GetPagedAsync(
        string? userId, OrderStatus? status, int page, int pageSize);

    Task<Order?> GetDetailsAsync(int id, string? userId = null);   // tracked
    Task<bool> OrderNumberExistsAsync(string orderNumber);
}