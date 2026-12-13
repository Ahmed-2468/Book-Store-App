using BookStoreApp.Dtos.Common;
using BookStoreApp.Dtos.Orders;
using BookStoreApp.Extensions;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;
    public OrdersController(IOrderService orders) => _orders = orders;

    // Check out
    [HttpPost]
    public async Task<ActionResult<OrderDetailsDto>> Checkout(CheckoutDto dto)
    {
        var order = await _orders.CheckoutAsync(User.GetUserId(), dto, Request.GetLang());
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    //  Orders pages (taps: ?status=InProgress | Completed | Canceled)
    [HttpGet]
    public async Task<ActionResult<PagedResult<OrderSummaryDto>>> GetMine([FromQuery] OrderQueryParams p)
        => Ok(await _orders.GetMyOrdersAsync(User.GetUserId(), p));

    // View order detail
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDetailsDto>> GetById(int id)
        => Ok(await _orders.GetByIdAsync(User.GetUserId(), id, Request.GetLang()));

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<OrderDetailsDto>> Cancel(int id)
        => Ok(await _orders.CancelAsync(User.GetUserId(), id, Request.GetLang()));

    // ---------- Admin ----------
    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public async Task<ActionResult<PagedResult<OrderSummaryDto>>> GetAll([FromQuery] OrderQueryParams p)
        => Ok(await _orders.GetAllOrdersAsync(p));

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<OrderDetailsDto>> UpdateStatus(int id, UpdateOrderStatusDto dto)
        => Ok(await _orders.UpdateStatusAsync(id, dto, Request.GetLang()));
}