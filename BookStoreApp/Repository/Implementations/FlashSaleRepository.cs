using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApp.Repository.Implementations;

public class FlashSaleRepository : GenericRepository<FlashSale>, IFlashSaleRepository
{
    public FlashSaleRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<FlashSale>> GetActiveWithBooksAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.FlashSales.AsNoTracking()
            .Include(f => f.Book).ThenInclude(b => b.Translations)
            .Where(f => f.StartAt <= now && f.EndAt > now
                     && f.Sold < f.StockLimit && f.Book.Stock > 0)
            .OrderBy(f => f.EndAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<FlashSale>> GetActiveByBookIdsAsync(IEnumerable<int> bookIds)
    {
        var now = DateTime.UtcNow;
        var ids = bookIds.Distinct().ToList();
        return await _context.FlashSales.AsNoTracking()
            .Where(f => ids.Contains(f.BookId)
                     && f.StartAt <= now && f.EndAt > now && f.Sold < f.StockLimit)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<FlashSale>> GetAllWithBooksAsync() =>
        await _context.FlashSales.AsNoTracking()
            .Include(f => f.Book).ThenInclude(b => b.Translations)
            .OrderByDescending(f => f.StartAt)
            .ToListAsync();

    public Task<FlashSale?> GetWithBookAsync(int id) =>
        _context.FlashSales
            .Include(f => f.Book).ThenInclude(b => b.Translations)
            .FirstOrDefaultAsync(f => f.Id == id);

    public Task<bool> HasOverlapAsync(int bookId, DateTime start, DateTime end, int? excludeId = null) =>
        _context.FlashSales.AnyAsync(f => f.BookId == bookId
                                  && f.StartAt < end && f.EndAt > start
                                  && (excludeId == null || f.Id != excludeId));

    // One atomic sentence: It will only succeed if the supply is working and the quantity is sufficient.
    public async Task<bool> TryIncreaseSoldAsync(int id, int quantity)
    {
        var now = DateTime.UtcNow;
        return await _context.FlashSales
            .Where(f => f.Id == id && f.StartAt <= now && f.EndAt > now
                     && f.Sold + quantity <= f.StockLimit)
            .ExecuteUpdateAsync(s => s.SetProperty(f => f.Sold, f => f.Sold + quantity)) == 1;
    }

    public async Task DecreaseSoldAsync(int id, int quantity) =>
        await _context.FlashSales
            .Where(f => f.Id == id && f.Sold >= quantity)
            .ExecuteUpdateAsync(s => s.SetProperty(f => f.Sold, f => f.Sold - quantity));
}