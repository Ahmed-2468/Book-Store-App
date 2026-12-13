using BookStoreApp.Models;

namespace BookStoreApp.Repository.Interfaces
{
    public interface IUnitOfWork
    {
        IRefreshTokenRepository RefreshTokens { get; }
        IPasswordResetCodeRepository PasswordResetCodes { get; }
        IBookRepository Books { get; }                       
        ICategoryRepository Categories { get; }              
        IGenericRepository<Publisher> Publishers { get; }
        ICartRepository Carts { get; }
        ICouponRepository Coupons { get; }
        IWishlistRepository Wishlist { get; }

        IOrderRepository Orders { get; }
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
        IReviewRepository Reviews { get; }
        IFlashSaleRepository FlashSales { get; }
        IContactMessageRepository ContactMessages { get; }
        IStatsRepository Stats { get; }
        Task<int> SaveChangesAsync();
    }
}
