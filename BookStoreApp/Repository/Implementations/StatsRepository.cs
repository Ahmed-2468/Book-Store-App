using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApp.Repository.Implementations;

public class StatsRepository : IStatsRepository
{
    private readonly AppDbContext _db;
    public StatsRepository(AppDbContext db) => _db = db;

    public Task<int> CountUsersAsync() => _db.Users.CountAsync();

    public Task<int> CountBooksAsync() => _db.Books.CountAsync();

    public async Task<Dictionary<OrderStatus, int>> CountOrdersByStatusAsync()
    {
        var rows = await _db.Orders.AsNoTracking()
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        return rows.ToDictionary(r => r.Status, r => r.Count);
    }

    public Task<decimal> SumOrdersTotalAsync(OrderStatus status) =>
        _db.Orders.Where(o => o.Status == status).SumAsync(o => o.Total);

    public async Task<IReadOnlyList<DailySalesRow>> GetDailySalesAsync(DateTime sinceUtc)
    {
        // Canceled orders are not sales, so they are excluded
        var rows = await _db.Orders.AsNoTracking()
            .Where(o => o.Status != OrderStatus.Canceled && o.CreatedAt >= sinceUtc)
            .GroupBy(o => o.CreatedAt.Date)
            .Select(g => new { Date = g.Key, Orders = g.Count(), Revenue = g.Sum(o => o.Total) })
            .OrderBy(x => x.Date)
            .ToListAsync();

        return rows.Select(r => new DailySalesRow(r.Date, r.Orders, r.Revenue)).ToList();
    }

    public async Task<IReadOnlyList<TopSellingRow>> GetTopSellingAsync(int take)
    {
        // Step 1: aggregate sales per book (canceled orders are excluded)
        var grouped = await _db.Orders.AsNoTracking()
            .Where(o => o.Status != OrderStatus.Canceled)
            .SelectMany(o => o.Items)
            .GroupBy(i => i.BookId)
            .Select(g => new
            {
                BookId = g.Key,
                Quantity = g.Sum(i => i.Quantity),
                Revenue = g.Sum(i => i.UnitPrice * i.Quantity)
            })
            .OrderByDescending(x => x.Quantity)
            .Take(take)
            .ToListAsync();

        // Step 2: load the books (with translations) for the winners
        var ids = grouped.Select(g => g.BookId).ToList();
        var books = await _db.Books.AsNoTracking()
            .Include(b => b.Translations)
            .Where(b => ids.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id);

        return grouped
            .Where(g => books.ContainsKey(g.BookId))
            .Select(g => new TopSellingRow(books[g.BookId], g.Quantity, g.Revenue))
            .ToList();
    }

    public async Task<IReadOnlyList<Book>> GetLowStockAsync(int threshold, int take) =>
        await _db.Books.AsNoTracking()
            .Include(b => b.Translations)
            .Where(b => b.Stock <= threshold)
            .OrderBy(b => b.Stock)
            .Take(take)
            .ToListAsync();
}