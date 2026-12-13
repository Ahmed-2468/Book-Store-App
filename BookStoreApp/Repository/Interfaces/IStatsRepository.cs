using BookStoreApp.Models;

namespace BookStoreApp.Repository.Interfaces;

public record TopSellingRow(Book Book, int Quantity, decimal Revenue);
public record DailySalesRow(DateTime Date, int Orders, decimal Revenue);

public interface IStatsRepository
{
    Task<int> CountUsersAsync();
    Task<int> CountBooksAsync();
    Task<Dictionary<OrderStatus, int>> CountOrdersByStatusAsync();
    Task<decimal> SumOrdersTotalAsync(OrderStatus status);
    Task<IReadOnlyList<DailySalesRow>> GetDailySalesAsync(DateTime sinceUtc);
    Task<IReadOnlyList<TopSellingRow>> GetTopSellingAsync(int take);
    Task<IReadOnlyList<Book>> GetLowStockAsync(int threshold, int take);
}