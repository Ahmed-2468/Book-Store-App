using BookStoreApp.Models;

namespace BookStoreApp.Repository.Interfaces
{
    public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
    {
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task<List<RefreshToken>> GetActiveByUserIdAsync(string userId);
    }
}
