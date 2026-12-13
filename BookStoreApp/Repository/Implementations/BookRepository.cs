using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApp.Repository.Implementations
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        public BookRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<(IReadOnlyList<Book> Items, int Total)> SearchAsync(BookFilter f)
        {
            var q = _context.Books.AsNoTracking().Include(b => b.Translations).AsQueryable();

            if (!string.IsNullOrWhiteSpace(f.Search))
            {
                var s = f.Search.Trim();
                q = q.Where(b => b.Author.Contains(s) || b.Translations.Any(t => t.Title.Contains(s)));
            }
            if (f.CategoryId.HasValue) q = q.Where(b => b.CategoryId == f.CategoryId);
            if (f.PublisherId.HasValue) q = q.Where(b => b.PublisherId == f.PublisherId);
            if (f.Year.HasValue) q = q.Where(b => b.Year == f.Year);
            if (f.MinPrice.HasValue) q = q.Where(b => b.Price >= f.MinPrice);
            if (f.MaxPrice.HasValue) q = q.Where(b => b.Price <= f.MaxPrice);

            q = f.SortBy switch
            {
                "price_asc" => q.OrderBy(b => b.Price),
                "price_desc" => q.OrderByDescending(b => b.Price),
                "rating" => q.OrderByDescending(b => b.RatingAverage).ThenByDescending(b => b.ReviewsCount),
                "year" => q.OrderByDescending(b => b.Year),
                _ => q.OrderByDescending(b => b.Id)       // newest
            };

            var total = await q.CountAsync();
            var items = await q.Skip((f.Page - 1) * f.PageSize).Take(f.PageSize).ToListAsync();
            return (items, total);
        }

        public Task<Book?> GetWithDetailsAsync(int id) =>
            _context.Books
                .Include(b => b.Translations)
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(b => b.Id == id);

        public async Task<IReadOnlyList<Book>> GetBestSellersAsync(int take) =>
            await _context.Books.AsNoTracking().Include(b => b.Translations)
                .Where(b => b.IsBestSeller)
                .OrderByDescending(b => b.RatingAverage)
                .Take(take).ToListAsync();

        public async Task<IReadOnlyList<Book>> GetTopRatedAsync(int take) =>
            await _context.Books.AsNoTracking().Include(b => b.Translations)
                .OrderByDescending(b => b.RatingAverage).ThenByDescending(b => b.ReviewsCount)
                .Take(take).ToListAsync();

        public async Task<IReadOnlyList<int>> GetYearsAsync() =>
            await _context.Books.AsNoTracking().Select(b => b.Year).Distinct()
                .OrderByDescending(y => y).ToListAsync();

        public Task<bool> AsinExistsAsync(string asin, int? excludeId = null) =>
            _context.Books.AnyAsync(b => b.Asin == asin && (excludeId == null || b.Id != excludeId));

        public Task<bool> IsInAnyOrderAsync(int bookId) =>
            _context.OrderItems.AnyAsync(i => i.BookId == bookId);

        // if the stock is enough, decrease it and return true, otherwise return false
        public async Task<bool> TryDecreaseStockAsync(int bookId, int quantity) =>
            await _context.Books
                .Where(b => b.Id == bookId && b.Stock >= quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(b => b.Stock, b => b.Stock - quantity)) == 1;

        public async Task IncreaseStockAsync(int bookId, int quantity) =>
            await _context.Books
                .Where(b => b.Id == bookId)
                .ExecuteUpdateAsync(s => s.SetProperty(b => b.Stock, b => b.Stock + quantity));
    }
}
