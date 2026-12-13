using BookStoreApp.Models;

namespace BookStoreApp.Repository.Interfaces;

public interface IReviewRepository : IGenericRepository<Review>
{
    Task<(IReadOnlyList<Review> Items, int Total)> GetPagedByBookAsync(int bookId, int page, int pageSize);
    Task<Review?> GetWithUserAsync(int id);                            // tracked
    Task<Review?> GetByUserAndBookAsync(string userId, int bookId);
    Task<(double Average, int Count)> GetStatsAsync(int bookId);
    Task<IReadOnlyDictionary<int, int>> GetDistributionAsync(int bookId);
    Task<bool> HasPurchasedAsync(string userId, int bookId);
}