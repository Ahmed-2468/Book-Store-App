using BookStoreApp.Models;

namespace BookStoreApp.Repository.Interfaces;

public interface IFlashSaleRepository : IGenericRepository<FlashSale>
{
    Task<IReadOnlyList<FlashSale>> GetActiveWithBooksAsync();
    Task<IReadOnlyList<FlashSale>> GetActiveByBookIdsAsync(IEnumerable<int> bookIds);
    Task<IReadOnlyList<FlashSale>> GetAllWithBooksAsync();
    Task<FlashSale?> GetWithBookAsync(int id);                     // tracked
    Task<bool> HasOverlapAsync(int bookId, DateTime start, DateTime end, int? excludeId = null);
    Task<bool> TryIncreaseSoldAsync(int id, int quantity);
    Task DecreaseSoldAsync(int id, int quantity);
}