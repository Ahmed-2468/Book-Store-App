using BookStoreApp.Dtos.Admin;
using BookStoreApp.Dtos.Orders;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using BookStoreApp.Services.Interfaces;

namespace BookStoreApp.Services.Implementations;

public class StatsService : IStatsService
{
    private const int SalesWindowDays = 30;
    private const int LowStockThreshold = 5;
    private const int ListSize = 5;

    private readonly IUnitOfWork _uow;
    public StatsService(IUnitOfWork uow) => _uow = uow;

    public async Task<AdminStatsDto> GetAdminStatsAsync(string lang)
    {
        // Queries run one after another on purpose: a single DbContext is not thread-safe
        var users = await _uow.Stats.CountUsersAsync();
        var books = await _uow.Stats.CountBooksAsync();

        var byStatus = await _uow.Stats.CountOrdersByStatusAsync();
        var inProgress = byStatus.GetValueOrDefault(OrderStatus.InProgress);
        var completed = byStatus.GetValueOrDefault(OrderStatus.Completed);
        var canceled = byStatus.GetValueOrDefault(OrderStatus.Canceled);

        var revenue = await _uow.Stats.SumOrdersTotalAsync(OrderStatus.Completed);
        var pending = await _uow.Stats.SumOrdersTotalAsync(OrderStatus.InProgress);
        var unread = await _uow.ContactMessages.CountUnreadAsync();

        var sales = await BuildDailySalesAsync();

        var top = (await _uow.Stats.GetTopSellingAsync(ListSize))
            .Select(r => new TopSellingBookDto(
                r.Book.Id, Title(r.Book, lang), r.Book.Author, r.Book.ImageUrl, r.Quantity, r.Revenue))
            .ToList();

        var lowStock = (await _uow.Stats.GetLowStockAsync(LowStockThreshold, ListSize))
            .Select(b => new LowStockBookDto(b.Id, Title(b, lang), b.Stock))
            .ToList();

        var (recent, _) = await _uow.Orders.GetPagedAsync(null, null, 1, ListSize);
        var recentOrders = recent.Select(ToSummaryDto).ToList();

        return new AdminStatsDto(
            users, books, inProgress + completed + canceled,
            new OrdersByStatusDto(inProgress, completed, canceled),
            revenue, pending, unread, sales, top, lowStock, recentOrders);
    }

    // Returns one entry per day for the whole window (days without sales get zeros)
    private async Task<IReadOnlyList<DailySalesDto>> BuildDailySalesAsync()
    {
        var since = DateTime.UtcNow.Date.AddDays(-(SalesWindowDays - 1));
        var rows = (await _uow.Stats.GetDailySalesAsync(since)).ToDictionary(r => r.Date.Date);

        return Enumerable.Range(0, SalesWindowDays).Select(i =>
        {
            var day = since.AddDays(i);
            rows.TryGetValue(day, out var row);
            return new DailySalesDto(DateOnly.FromDateTime(day), row?.Orders ?? 0, row?.Revenue ?? 0m);
        }).ToList();
    }

    private static string Title(Book b, string lang) =>
        (b.Translations.FirstOrDefault(t => t.Lang == lang) ?? b.Translations.FirstOrDefault())?.Title ?? "";

    private static OrderSummaryDto ToSummaryDto(Order o) =>
        new(o.Id, o.OrderNumber, o.Status, o.CreatedAt, o.ShippingAddress, o.Total,
            o.Items.Sum(i => i.Quantity),
            o.User is null ? null : $"{o.User.FirstName} {o.User.LastName}");
}