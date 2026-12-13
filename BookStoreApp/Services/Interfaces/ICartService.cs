using BookStoreApp.Dtos.Cart;

namespace BookStoreApp.Services.Interfaces;

public interface ICartService
{
    Task<CartDto> GetAsync(string userId, string lang);
    Task<int> GetCountAsync(string userId);
    Task<CartDto> AddItemAsync(string userId, AddToCartDto dto, string lang);
    Task<CartDto> UpdateItemAsync(string userId, int itemId, UpdateCartItemDto dto, string lang);
    Task<CartDto> RemoveItemAsync(string userId, int itemId, string lang);
    Task<CartDto> ClearAsync(string userId, string lang);
    Task<CartDto> ApplyCouponAsync(string userId, string code, string lang);
    Task<CartDto> RemoveCouponAsync(string userId, string lang);
}