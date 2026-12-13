using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApp.Repository.Implementations;

public class WishlistRepository : IWishlistRepository
{
    private readonly AppDbContext _context;
    public WishlistRepository(AppDbContext context) => _context = context;

    public Task<List<WishlistItem>> GetByUserAsync(string userId) =>
        _context.WishlistItems
            .Include(w => w.Book).ThenInclude(b => b.Translations)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.AddedAt)
            .ToListAsync();

    public Task<WishlistItem?> GetAsync(string userId, int bookId) =>
        _context.WishlistItems.FirstOrDefaultAsync(w => w.UserId == userId && w.BookId == bookId);

    public async Task<IReadOnlyList<int>> GetBookIdsAsync(string userId) =>
        await _context.WishlistItems.AsNoTracking()
            .Where(w => w.UserId == userId).Select(w => w.BookId).ToListAsync();

    public Task<int> CountAsync(string userId) =>
        _context.WishlistItems.CountAsync(w => w.UserId == userId);

    public async Task AddAsync(WishlistItem item) => await _context.WishlistItems.AddAsync(item);
    public void Remove(WishlistItem item) => _context.WishlistItems.Remove(item);
    public void RemoveRange(IEnumerable<WishlistItem> items) => _context.WishlistItems.RemoveRange(items);
}