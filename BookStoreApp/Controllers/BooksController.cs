using BookStoreApp.Dtos.Books;
using BookStoreApp.Dtos.Common;
using BookStoreApp.Extensions;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _books;
    public BooksController(IBookService books) => _books = books;

    // ---------- Public ----------
    [HttpGet]
    public async Task<ActionResult<PagedResult<BookListDto>>> Get([FromQuery] BookQueryParams p)
        => Ok(await _books.GetBooksAsync(p, Request.GetLang()));

    [HttpGet("filters")]
    public async Task<ActionResult<BookFiltersDto>> Filters()
        => Ok(await _books.GetFiltersAsync(Request.GetLang()));

    [HttpGet("best-sellers")]
    public async Task<ActionResult<IReadOnlyList<BookListDto>>> BestSellers([FromQuery] int take = 8)
        => Ok(await _books.GetBestSellersAsync(Request.GetLang(), take));

    [HttpGet("recommended")]
    public async Task<ActionResult<IReadOnlyList<BookListDto>>> Recommended([FromQuery] int take = 8)
        => Ok(await _books.GetRecommendedAsync(Request.GetLang(), take));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDetailsDto>> GetById(int id)
        => Ok(await _books.GetByIdAsync(id, Request.GetLang()));

    // ---------- Admin ----------
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<BookDetailsDto>> Create(BookUpsertDto dto)
    {
        var created = await _books.CreateAsync(dto, Request.GetLang());
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookDetailsDto>> Update(int id, BookUpsertDto dto)
        => Ok(await _books.UpdateAsync(id, dto, Request.GetLang()));

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _books.DeleteAsync(id);
        return NoContent();
    }
}