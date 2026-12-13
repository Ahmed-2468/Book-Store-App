using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApp.Repository.Implementations;

public class ReviewRepository : GenericRepository<Review>, IReviewRepository
{
    public ReviewRepository(AppDbContext context) : base(context) { }

    public async Task<(IReadOnlyList<Review> Items, int Total)> GetPagedByBookAsync(int bookId, int page, int pageSize)
    {
        var q = _context.Reviews.AsNoTracking().Include(r => r.User).Where(r => r.BookId == bookId);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(r => r.CreatedAt)
                           .Skip((page - 1) * pageSize).Take(pageSize)
                           .ToListAsync();
        return (items, total);
    }

    public Task<Review?> GetWithUserAsync(int id) =>
        _context.Reviews.Include(r => r.User).FirstOrDefaultAsync(r => r.Id == id);

    public Task<Review?> GetByUserAndBookAsync(string userId, int bookId) =>
        _context.Reviews.FirstOrDefaultAsync(r => r.UserId == userId && r.BookId == bookId);

    public async Task<(double Average, int Count)> GetStatsAsync(int bookId)
    {
        var q = _context.Reviews.Where(r => r.BookId == bookId);

        var count = await q.CountAsync();
        if (count == 0) return (0, 0);

        var average = await q.AverageAsync(r => (double)r.Rating);
        return (average, count);
    }

    public async Task<IReadOnlyDictionary<int, int>> GetDistributionAsync(int bookId)
    {
        var rows = await _context.Reviews.AsNoTracking()
            .Where(r => r.BookId == bookId)
            .GroupBy(r => r.Rating)
            .Select(g => new { Stars = g.Key, Count = g.Count() })
            .ToListAsync();

        return Enumerable.Range(1, 5).ToDictionary(
            star => star,
            star => rows.FirstOrDefault(r => r.Stars == star)?.Count ?? 0);
    }

    // Purchased and received: Order completed containing the book
    public Task<bool> HasPurchasedAsync(string userId, int bookId) =>
        _context.Orders.AnyAsync(o => o.UserId == userId
                              && o.Status == OrderStatus.Completed
                              && o.Items.Any(i => i.BookId == bookId));
}