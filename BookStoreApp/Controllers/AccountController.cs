using BookStoreApp.Dtos.Account;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using BookStoreApp.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AccountController : ControllerBase
    {

        private readonly IAccountService _account;
        public AccountController(IAccountService account) => _account = account;

        // Show Profile
        [HttpGet("profile")]
        public async Task<ActionResult<ProfileDto>> GetProfile() 
             =>Ok(await _account.GetProfileAsync(User.GetUserId()));
        

        //  "Update information"
        [HttpPut("profile")]
        public async Task<ActionResult<ProfileDto>> UpdateProfile(UpdateProfileDto dto)
            => Ok(await _account.UpdateProfileAsync(User.GetUserId(), dto));

        // Change password 
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            await _account.ChangePasswordAsync(User.GetUserId(), dto);
            return Ok(new { message = "Password changed. Please log in again." });
        }

    }
}
