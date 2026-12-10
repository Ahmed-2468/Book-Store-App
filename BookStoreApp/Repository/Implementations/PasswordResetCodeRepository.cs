using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApp.Repository.Implementations
{
    public class PasswordResetCodeRepository : GenericRepository<PasswordResetCode>, IPasswordResetCodeRepository
    {
        public PasswordResetCodeRepository(AppDbContext context) : base(context)
        {
        }

        public Task<List<PasswordResetCode>> GetUnusedByUserIdAsync(string userId) =>
       _context.PasswordResetCodes.Where(c => c.UserId == userId && !c.IsUsed).ToListAsync();

        public Task<PasswordResetCode?> GetLatestValidAsync(string userId) =>
            _context.PasswordResetCodes
                .Where(c => c.UserId == userId && !c.IsUsed && c.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(c => c.Id)
                .FirstOrDefaultAsync();
    }
}
