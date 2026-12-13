using BookStoreApp.Dtos.Cart;
using BookStoreApp.Dtos.Wishlist;

namespace BookStoreApp.Services.Interfaces;

public interface IWishlistService
{
    Task<WishlistDto> GetAsync(string userId, string lang);
    Task<int> GetCountAsync(string userId);
    Task<IReadOnlyList<int>> GetBookIdsAsync(string userId);
    Task<WishlistDto> AddAsync(string userId, int bookId, string lang);
    Task<WishlistDto> RemoveAsync(string userId, int bookId, string lang);
    Task<CartDto> MoveToCartAsync(string userId, int bookId, string lang);
    Task<MoveAllResultDto> MoveAllToCartAsync(string userId, string lang);
}