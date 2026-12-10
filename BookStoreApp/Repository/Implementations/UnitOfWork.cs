using BookStoreApp.Data;
using BookStoreApp.Repository.Interfaces;

namespace BookStoreApp.Repository.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            RefreshTokens = new RefreshTokenRepository(context);
            PasswordResetCodes = new PasswordResetCodeRepository(context);
        }

        public IRefreshTokenRepository RefreshTokens { get; }
        public IPasswordResetCodeRepository PasswordResetCodes { get; }

        public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
