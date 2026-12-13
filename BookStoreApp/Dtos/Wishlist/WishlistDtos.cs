using BookStoreApp.Dtos.Cart;

namespace BookStoreApp.Dtos.Wishlist;

public record WishlistItemDto(
    int BookId, string Title, string Author, string Description,
    string ImageUrl, string Asin, decimal Price, bool FreeShipping,
    bool InStock, DateTime AddedAt);

public record WishlistDto(IReadOnlyList<WishlistItemDto> Items, int ItemsCount, decimal TotalPrice);

public record MoveAllResultDto(CartDto Cart, int MovedCount, IReadOnlyList<int> SkippedBookIds);