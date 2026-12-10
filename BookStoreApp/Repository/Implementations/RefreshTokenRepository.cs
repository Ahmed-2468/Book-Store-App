using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApp.Repository.Implementations
{
    public class RefreshTokenRepository : GenericRepository<RefreshToken>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(AppDbContext context) : base(context)
        {
        }

        public Task<RefreshToken?> GetByTokenAsync(string token) =>
            _context.RefreshTokens.FirstOrDefaultAsync(t => t.Token == token);
        public Task<List<RefreshToken>> GetActiveByUserIdAsync(string userId) =>      
        _context.RefreshTokens.Where(t => t.UserId == userId && !t.IsRevoked).ToListAsync();
        


    }
}
