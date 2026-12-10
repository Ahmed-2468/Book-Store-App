using BookStoreApp.Dtos.Auth;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) => _auth = auth;

        // صفحة Register
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
            => Ok(await _auth.RegisterAsync(dto));

        // صفحة Login (فيها Remember me)
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
            => Ok(await _auth.LoginAsync(dto));

        // تجديد الـ Access Token
        [HttpPost("refresh-token")]
        public async Task<ActionResult<AuthResponseDto>> Refresh(RefreshTokenDto dto)
            => Ok(await _auth.RefreshAsync(dto.RefreshToken));

        // Logout
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(RefreshTokenDto dto)
        {
            await _auth.LogoutAsync(dto.RefreshToken);
            return NoContent();
        }

        // صفحة Forget Password: "Send reset code"
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            await _auth.ForgotPasswordAsync(dto.Email);
            return Ok(new { message = "If the email exists, a reset code has been sent." });
        }

        // إدخال الكود والباسورد الجديد
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            await _auth.ResetPasswordAsync(dto);
            return Ok(new { message = "Password has been reset successfully." });
        }
    }
}
