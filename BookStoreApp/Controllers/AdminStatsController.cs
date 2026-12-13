using BookStoreApp.Dtos.Admin;
using BookStoreApp.Extensions;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.Controllers;

[ApiController]
[Route("api/admin/stats")]
[Authorize(Roles = "Admin")]
public class AdminStatsController : ControllerBase
{
    private readonly IStatsService _stats;
    public AdminStatsController(IStatsService stats) => _stats = stats;

    [HttpGet]
    public async Task<ActionResult<AdminStatsDto>> Get()
        => Ok(await _stats.GetAdminStatsAsync(Request.GetLang()));
}