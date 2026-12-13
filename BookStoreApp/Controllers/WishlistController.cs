using BookStoreApp.Dtos.Cart;
using BookStoreApp.Dtos.Wishlist;
using BookStoreApp.Extensions;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly IWishlistService _wishlist;
    public WishlistController(IWishlistService wishlist) => _wishlist = wishlist;

    [HttpGet]
    public async Task<ActionResult<WishlistDto>> Get()
        => Ok(await _wishlist.GetAsync(User.GetUserId(), Request.GetLang()));

    // عدّاد أيقونة القلب
    [HttpGet("count")]
    public async Task<ActionResult<object>> Count()
        => Ok(new { count = await _wishlist.GetCountAsync(User.GetUserId()) });

    // أرقام الكتب اللي في الـ Wishlist (عشان الفرونت يلوّن القلوب)
    [HttpGet("ids")]
    public async Task<ActionResult<IReadOnlyList<int>>> Ids()
        => Ok(await _wishlist.GetBookIdsAsync(User.GetUserId()));

    [HttpPost("{bookId:int}")]
    public async Task<ActionResult<WishlistDto>> Add(int bookId)
        => Ok(await _wishlist.AddAsync(User.GetUserId(), bookId, Request.GetLang()));

    [HttpDelete("{bookId:int}")]
    public async Task<ActionResult<WishlistDto>> Remove(int bookId)
        => Ok(await _wishlist.RemoveAsync(User.GetUserId(), bookId, Request.GetLang()));

    // Move to cart (كتاب واحد)
    [HttpPost("{bookId:int}/move-to-cart")]
    public async Task<ActionResult<CartDto>> MoveToCart(int bookId)
        => Ok(await _wishlist.MoveToCartAsync(User.GetUserId(), bookId, Request.GetLang()));

    // Move to cart (الكل) و Check out
    [HttpPost("move-all-to-cart")]
    public async Task<ActionResult<MoveAllResultDto>> MoveAllToCart()
        => Ok(await _wishlist.MoveAllToCartAsync(User.GetUserId(), Request.GetLang()));
}