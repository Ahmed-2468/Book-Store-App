using BookStoreApp.Dtos.Cart;
using BookStoreApp.Dtos.Wishlist;
using BookStoreApp.Exceptions;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using BookStoreApp.Services.Interfaces;

namespace BookStoreApp.Services.Implementations;

public class WishlistService : IWishlistService
{
    private readonly IUnitOfWork _uow;
    private readonly ICartService _cart;
    private readonly IPricingService _pricing;

    public WishlistService(IUnitOfWork uow, ICartService cart, IPricingService pricing)
    {
        _uow = uow;
        _cart = cart;
        _pricing = pricing;
    }

    // ---------------- Read ----------------
    public async Task<WishlistDto> GetAsync(string userId, string lang)
    {
        var entries = await _uow.Wishlist.GetByUserAsync(userId);

        var items = entries.Select(w =>
        {
            var b = w.Book;
            var t = b.Translations.FirstOrDefault(x => x.Lang == lang) ?? b.Translations.FirstOrDefault();

            return new WishlistItemDto(
                b.Id, t?.Title ?? "", b.Author, t?.Description ?? "", b.ImageUrl, b.Asin,
                _pricing.GetUnitPrice(b), b.FreeShipping, b.Stock > 0, w.AddedAt);
        }).ToList();

        return new WishlistDto(items, items.Count, items.Sum(i => i.Price));
    }

    public Task<int> GetCountAsync(string userId) => _uow.Wishlist.CountAsync(userId);

    public Task<IReadOnlyList<int>> GetBookIdsAsync(string userId) => _uow.Wishlist.GetBookIdsAsync(userId);

    // ---------------- Add / Remove ----------------
    public async Task<WishlistDto> AddAsync(string userId, int bookId, string lang)
    {
        if (await _uow.Books.GetByIdAsync(bookId) is null)
            throw new NotFoundException("Book not found");

        // if the book is already in the wishlist, we don't add it again,
        // but we still return the updated wishlist
        if (await _uow.Wishlist.GetAsync(userId, bookId) is null)
        {
            await _uow.Wishlist.AddAsync(new WishlistItem { UserId = userId, BookId = bookId });
            await _uow.SaveChangesAsync();
        }

        return await GetAsync(userId, lang);
    }

    public async Task<WishlistDto> RemoveAsync(string userId, int bookId, string lang)
    {
        var item = await _uow.Wishlist.GetAsync(userId, bookId)
                   ?? throw new NotFoundException("Book is not in your wishlist");

        _uow.Wishlist.Remove(item);
        await _uow.SaveChangesAsync();

        return await GetAsync(userId, lang);
    }

    // ---------------- Move to cart ----------------
    public async Task<CartDto> MoveToCartAsync(string userId, int bookId, string lang)
    {
        var item = await _uow.Wishlist.GetAsync(userId, bookId)
                   ?? throw new NotFoundException("Book is not in your wishlist");

        // if the book is not available, we don't move it to the cart,
        // but we still remove it from the wishlist
        var cart = await _cart.AddItemAsync(userId, new AddToCartDto { BookId = bookId, Quantity = 1 }, lang);

        _uow.Wishlist.Remove(item);
        await _uow.SaveChangesAsync();

        return cart;
    }

    public async Task<MoveAllResultDto> MoveAllToCartAsync(string userId, string lang)
    {
        var entries = await _uow.Wishlist.GetByUserAsync(userId);
        if (entries.Count == 0)
            throw new BadRequestException("Your wishlist is empty");

        var moved = new List<WishlistItem>();
        var skipped = new List<int>();

        foreach (var entry in entries)
        {
            try
            {
                await _cart.AddItemAsync(userId, new AddToCartDto { BookId = entry.BookId, Quantity = 1 }, lang);
                moved.Add(entry);
            }
            catch (BadRequestException)
            {
                skipped.Add(entry.BookId);       // Out of stock
            }
        }

        _uow.Wishlist.RemoveRange(moved);
        await _uow.SaveChangesAsync();

        return new MoveAllResultDto(await _cart.GetAsync(userId, lang), moved.Count, skipped);
    }
}