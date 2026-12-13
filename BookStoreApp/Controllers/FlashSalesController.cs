using BookStoreApp.Dtos.FlashSales;
using BookStoreApp.Extensions;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.Controllers;

[ApiController]
[Route("api/flash-sales")]
public class FlashSalesController : ControllerBase
{
    private readonly IFlashSaleService _sales;
    public FlashSalesController(IFlashSaleService sales) => _sales = sales;

    //Flash Sale section in Home (General)
    [AllowAnonymous]
    [HttpGet("active")]
    public async Task<ActionResult<ActiveFlashSalesDto>> Active()
        => Ok(await _sales.GetActiveAsync(Request.GetLang()));

    // ---------- Admin ----------
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FlashSaleAdminDto>>> GetAll()
        => Ok(await _sales.GetAllAsync(Request.GetLang()));

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<FlashSaleAdminDto>> Create(FlashSaleUpsertDto dto)
    {
        var created = await _sales.CreateAsync(dto, Request.GetLang());
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<FlashSaleAdminDto>> Update(int id, FlashSaleUpsertDto dto)
        => Ok(await _sales.UpdateAsync(id, dto, Request.GetLang()));

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _sales.DeleteAsync(id);
        return NoContent();
    }
}