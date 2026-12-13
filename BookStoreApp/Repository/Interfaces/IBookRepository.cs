using BookStoreApp.Models;

namespace BookStoreApp.Repository.Interfaces;

public interface IBookRepository : IGenericRepository<Book>
{
    Task<(IReadOnlyList<Book> Items, int Total)> SearchAsync(BookFilter filter);
    Task<Book?> GetWithDetailsAsync(int id);                 // tracked (for updates)
    Task<IReadOnlyList<Book>> GetBestSellersAsync(int take);
    Task<IReadOnlyList<Book>> GetTopRatedAsync(int take);
    Task<IReadOnlyList<int>> GetYearsAsync();
    Task<bool> AsinExistsAsync(string asin, int? excludeId = null);
    Task<bool> IsInAnyOrderAsync(int bookId);
    Task<bool> TryDecreaseStockAsync(int bookId, int quantity);
    Task IncreaseStockAsync(int bookId, int quantity);
}