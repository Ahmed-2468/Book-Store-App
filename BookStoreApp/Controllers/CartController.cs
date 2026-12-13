using BookStoreApp.Dtos.Cart;
using BookStoreApp.Extensions;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cart;
    public CartController(ICartService cart) => _cart = cart;

    [HttpGet]
    public async Task<ActionResult<CartDto>> Get()
        => Ok(await _cart.GetAsync(User.GetUserId(), Request.GetLang()));

    // العدّاد على أيقونة الكارت
    [HttpGet("count")]
    public async Task<ActionResult<object>> Count()
        => Ok(new { count = await _cart.GetCountAsync(User.GetUserId()) });

    // Add To Cart
    [HttpPost("items")]
    public async Task<ActionResult<CartDto>> Add(AddToCartDto dto)
        => Ok(await _cart.AddItemAsync(User.GetUserId(), dto, Request.GetLang()));

    // أزرار + / -
    [HttpPatch("items/{itemId:int}")]
    public async Task<ActionResult<CartDto>> Update(int itemId, UpdateCartItemDto dto)
        => Ok(await _cart.UpdateItemAsync(User.GetUserId(), itemId, dto, Request.GetLang()));

    // Remove
    [HttpDelete("items/{itemId:int}")]
    public async Task<ActionResult<CartDto>> Remove(int itemId)
        => Ok(await _cart.RemoveItemAsync(User.GetUserId(), itemId, Request.GetLang()));

    [HttpDelete]
    public async Task<ActionResult<CartDto>> Clear()
        => Ok(await _cart.ClearAsync(User.GetUserId(), Request.GetLang()));

    // Have a discount code? Apply
    [HttpPost("coupon")]
    public async Task<ActionResult<CartDto>> ApplyCoupon(ApplyCouponDto dto)
        => Ok(await _cart.ApplyCouponAsync(User.GetUserId(), dto.Code, Request.GetLang()));

    [HttpDelete("coupon")]
    public async Task<ActionResult<CartDto>> RemoveCoupon()
        => Ok(await _cart.RemoveCouponAsync(User.GetUserId(), Request.GetLang()));
}