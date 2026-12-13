using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApp.Repository.Implementations;

public class CartRepository : GenericRepository<Cart>, ICartRepository
{
    public CartRepository(AppDbContext context) : base(context) { }

    public Task<Cart?> GetByUserIdAsync(string userId) =>
        _context.Carts
            .Include(c => c.Items).ThenInclude(i => i.Book).ThenInclude(b => b.Translations)
            .FirstOrDefaultAsync(c => c.UserId == userId);

    public Task<int> GetItemsCountAsync(string userId) =>
        _context.Carts.Where(c => c.UserId == userId)
                 .SelectMany(c => c.Items)
                 .SumAsync(i => i.Quantity);

    public void RemoveItem(CartItem item) => _context.CartItems.Remove(item);
    public void RemoveItems(IEnumerable<CartItem> items) => _context.CartItems.RemoveRange(items);
}