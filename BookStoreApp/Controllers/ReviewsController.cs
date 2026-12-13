using BookStoreApp.Dtos.Reviews;
using BookStoreApp.Extensions;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.Controllers;

[ApiController]
[Route("api")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviews;
    public ReviewsController(IReviewService reviews) => _reviews = reviews;

    // General: Anyone who sees the ratings (and if she sold a token, we know her ratings are: IsMine)
    [AllowAnonymous]
    [HttpGet("books/{bookId:int}/reviews")]
    public async Task<ActionResult<ReviewsPageDto>> GetByBook(int bookId, [FromQuery] ReviewQueryParams p)
    {
        var userId = User.Identity?.IsAuthenticated == true ? User.GetUserId() : null;
        return Ok(await _reviews.GetByBookAsync(bookId, p, userId));
    }

    // The front panel knows whether to display the evaluation form or not.أ
    [Authorize]
    [HttpGet("books/{bookId:int}/reviews/status")]
    public async Task<ActionResult<ReviewStatusDto>> Status(int bookId)
        => Ok(await _reviews.GetStatusAsync(User.GetUserId(), bookId));

    [Authorize]
    [HttpPost("books/{bookId:int}/reviews")]
    public async Task<ActionResult<ReviewDto>> Create(int bookId, ReviewInputDto dto)
    {
        var review = await _reviews.CreateAsync(User.GetUserId(), bookId, dto);
        return StatusCode(StatusCodes.Status201Created, review);
    }

    [Authorize]
    [HttpPut("reviews/{id:int}")]
    public async Task<ActionResult<ReviewDto>> Update(int id, ReviewInputDto dto)
        => Ok(await _reviews.UpdateAsync(User.GetUserId(), id, dto));

    [Authorize]
    [HttpDelete("reviews/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _reviews.DeleteAsync(User.GetUserId(), User.IsInRole("Admin"), id);
        return NoContent();
    }
}