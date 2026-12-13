using BookStoreApp.Models;

namespace BookStoreApp.Repository.Interfaces;

public interface IWishlistRepository
{
    Task<List<WishlistItem>> GetByUserAsync(string userId);        // whishlist items with books and its translations (tracked)
    Task<WishlistItem?> GetAsync(string userId, int bookId);
    Task<IReadOnlyList<int>> GetBookIdsAsync(string userId);
    Task<int> CountAsync(string userId);
    Task AddAsync(WishlistItem item);
    void Remove(WishlistItem item);
    void RemoveRange(IEnumerable<WishlistItem> items);
}