using BookStoreApp.Dtos.Orders;

namespace BookStoreApp.Dtos.Admin;

public record OrdersByStatusDto(int InProgress, int Completed, int Canceled);

public record DailySalesDto(DateOnly Date, int Orders, decimal Revenue);

public record TopSellingBookDto(
    int BookId, string Title, string Author, string ImageUrl, int QuantitySold, decimal Revenue);

public record LowStockBookDto(int BookId, string Title, int Stock);

public record AdminStatsDto(
    int TotalUsers,
    int TotalBooks,
    int TotalOrders,
    OrdersByStatusDto Orders,
    decimal TotalRevenue,          // Completed orders only
    decimal PendingRevenue,        // Orders still in progress
    int UnreadMessages,
    IReadOnlyList<DailySalesDto> SalesLast30Days,
    IReadOnlyList<TopSellingBookDto> TopSellingBooks,
    IReadOnlyList<LowStockBookDto> LowStockBooks,
    IReadOnlyList<OrderSummaryDto> RecentOrders);