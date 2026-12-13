using BookStoreApp.Models;

namespace BookStoreApp.Repository.Interfaces;

public interface ICartRepository : IGenericRepository<Cart>
{
    Task<Cart?> GetByUserIdAsync(string userId);       // Books and its translations (tracked)
    Task<int> GetItemsCountAsync(string userId);
    void RemoveItem(CartItem item);
    void RemoveItems(IEnumerable<CartItem> items);
}