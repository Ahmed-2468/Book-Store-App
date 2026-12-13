using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;


namespace BookStoreApp.Repository.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private IDbContextTransaction? _tx;

        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            RefreshTokens = new RefreshTokenRepository(context);
            PasswordResetCodes = new PasswordResetCodeRepository(context);
            Books = new BookRepository(context);                        
            Categories = new CategoryRepository(context);              
            Publishers = new GenericRepository<Publisher>(context);
            Carts = new CartRepository(context);
            Coupons = new CouponRepository(context);
            Wishlist = new WishlistRepository(context);
            Orders = new OrderRepository(context);
            Reviews = new ReviewRepository(context);
            FlashSales = new FlashSaleRepository(context);
            ContactMessages = new ContactMessageRepository(context);
            Stats = new StatsRepository(context);


        }

        public IRefreshTokenRepository RefreshTokens { get; }
        public IPasswordResetCodeRepository PasswordResetCodes { get; }
        public IBookRepository Books { get; }
        public ICategoryRepository Categories { get; }
        public IGenericRepository<Publisher> Publishers { get; }
        public ICartRepository Carts { get; }
        public ICouponRepository Coupons { get; }
        public IWishlistRepository Wishlist { get; }

        public IOrderRepository Orders { get; }

        public async Task BeginTransactionAsync() => _tx = await _context.Database.BeginTransactionAsync();

        public async Task CommitAsync()
        {
            if (_tx is null) return;
            await _tx.CommitAsync();
            await _tx.DisposeAsync();
            _tx = null;
        }

        public async Task RollbackAsync()
        {
            if (_tx is null) return;
            await _tx.RollbackAsync();
            await _tx.DisposeAsync();
            _tx = null;
        }

        public IReviewRepository Reviews { get; }
        public IFlashSaleRepository FlashSales { get; }

        public IContactMessageRepository ContactMessages { get; }
        public IStatsRepository Stats { get; }
        public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
