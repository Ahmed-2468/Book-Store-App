using BookStoreApp.Dtos.Cart;
using BookStoreApp.Exceptions;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using BookStoreApp.Services.Interfaces;

namespace BookStoreApp.Services.Implementations;

public class CartService : ICartService
{
    private readonly IUnitOfWork _uow;
    private readonly IPricingService _pricing;

    public CartService(IUnitOfWork uow, IPricingService pricing)
    {
        _uow = uow;
        _pricing = pricing;
    }

    // ---------------- Read ----------------
    public async Task<CartDto> GetAsync(string userId, string lang)
    {
        var cart = await _uow.Carts.GetByUserIdAsync(userId);
        return await BuildDtoAsync(cart, lang);
    }

    public Task<int> GetCountAsync(string userId) => _uow.Carts.GetItemsCountAsync(userId);

    // ---------------- Items ----------------
    public async Task<CartDto> AddItemAsync(string userId, AddToCartDto dto, string lang)
    {
        var book = await _uow.Books.GetByIdAsync(dto.BookId)
                   ?? throw new NotFoundException("Book not found");

        if (book.Stock <= 0)
            throw new BadRequestException("This book is out of stock");

        var cart = await _uow.Carts.GetByUserIdAsync(userId);
        if (cart is null)
        {
            cart = new Cart { UserId = userId };
            await _uow.Carts.AddAsync(cart);
        }

        var existing = cart.Items.FirstOrDefault(i => i.BookId == dto.BookId);
        var newQty = (existing?.Quantity ?? 0) + dto.Quantity;

        if (newQty > book.Stock)
            throw new BadRequestException($"Only {book.Stock} copies left in stock");

        if (existing is null)
            cart.Items.Add(new CartItem { BookId = dto.BookId, Quantity = newQty });
        else
            existing.Quantity = newQty;

        await _uow.SaveChangesAsync();
        return await GetAsync(userId, lang);
    }

    public async Task<CartDto> UpdateItemAsync(string userId, int itemId, UpdateCartItemDto dto, string lang)
    {
        var cart = await GetCartOrThrowAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.Id == itemId)
                   ?? throw new NotFoundException("Item not found in your cart");

        if (dto.Quantity > item.Book.Stock)
            throw new BadRequestException($"Only {item.Book.Stock} copies left in stock");

        item.Quantity = dto.Quantity;
        await _uow.SaveChangesAsync();
        return await GetAsync(userId, lang);
    }

    public async Task<CartDto> RemoveItemAsync(string userId, int itemId, string lang)
    {
        var cart = await GetCartOrThrowAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.Id == itemId)
                   ?? throw new NotFoundException("Item not found in your cart");

        _uow.Carts.RemoveItem(item);
        if (cart.Items.Count == 1) cart.CouponCode = null;   // آخر عنصر: شيل الكوبون كمان

        await _uow.SaveChangesAsync();
        return await GetAsync(userId, lang);
    }

    public async Task<CartDto> ClearAsync(string userId, string lang)
    {
        var cart = await _uow.Carts.GetByUserIdAsync(userId);
        if (cart is not null)
        {
            _uow.Carts.RemoveItems(cart.Items);
            cart.CouponCode = null;
            await _uow.SaveChangesAsync();
        }
        return await GetAsync(userId, lang);
    }

    // ---------------- Coupon ----------------
    public async Task<CartDto> ApplyCouponAsync(string userId, string code, string lang)
    {
        var cart = await GetCartOrThrowAsync(userId);
        if (cart.Items.Count == 0)
            throw new BadRequestException("Your cart is empty");

        var coupon = await _uow.Coupons.GetByCodeAsync(code.Trim())
                     ?? throw new BadRequestException("Invalid discount code");

        if (!_pricing.IsCouponValid(coupon))
            throw new BadRequestException("This discount code has expired or is no longer available");

        cart.CouponCode = coupon.Code;
        await _uow.SaveChangesAsync();
        return await GetAsync(userId, lang);
    }

    public async Task<CartDto> RemoveCouponAsync(string userId, string lang)
    {
        var cart = await _uow.Carts.GetByUserIdAsync(userId);
        if (cart is not null && cart.CouponCode is not null)
        {
            cart.CouponCode = null;
            await _uow.SaveChangesAsync();
        }
        return await GetAsync(userId, lang);
    }

    // ---------------- Helpers ----------------
    private async Task<Cart> GetCartOrThrowAsync(string userId) =>
        await _uow.Carts.GetByUserIdAsync(userId)
        ?? throw new NotFoundException("Your cart is empty");

    private async Task<CartDto> BuildDtoAsync(Cart? cart, string lang)
    {
        if (cart is null || cart.Items.Count == 0)
            return new CartDto(new List<CartItemDto>(), _pricing.Calculate(Array.Empty<PricedLine>(), null));

        Coupon? coupon = null;
        if (!string.IsNullOrEmpty(cart.CouponCode))
            coupon = await _uow.Coupons.GetByCodeAsync(cart.CouponCode);

        var flash = await _pricing.GetActiveFlashPricesAsync(cart.Items.Select(i => i.BookId));

        var priced = cart.Items.OrderBy(i => i.Id)
            .Select(i => (Item: i, Price: _pricing.ResolveLine(i.Book, i.Quantity, flash)))
            .ToList();

        var lines = priced.Select(p => new PricedLine(p.Item.Book, p.Item.Quantity, p.Price.UnitPrice)).ToList();
        var summary = _pricing.Calculate(lines, coupon);

        var items = priced.Select(p =>
        {
            var i = p.Item;
            var t = i.Book.Translations.FirstOrDefault(x => x.Lang == lang)
                    ?? i.Book.Translations.FirstOrDefault();

            return new CartItemDto(
                i.Id, i.BookId, t?.Title ?? "", i.Book.Author, t?.Description ?? "",
                i.Book.ImageUrl, i.Book.Asin, p.Price.UnitPrice, i.Quantity,
                p.Price.UnitPrice * i.Quantity, i.Book.FreeShipping,
                i.Book.Stock, i.Book.Stock >= i.Quantity,
                p.Price.RegularPrice, p.Price.FlashSaleId.HasValue);
        }).ToList();

        return new CartDto(items, summary);
    }
}