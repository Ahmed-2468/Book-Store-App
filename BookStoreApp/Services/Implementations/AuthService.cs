using BookStoreApp.Dtos.Auth;
using BookStoreApp.Exceptions;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace BookStoreApp.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IUnitOfWork _uow;           // ✅
        private readonly ITokenService _tokens;
        private readonly IEmailService _email;

        public AuthService(UserManager<AppUser> userManager, IUnitOfWork uow, ITokenService tokens, IEmailService email)
        {
            _userManager = userManager; _uow = uow; _tokens = tokens; _email = email;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            if ( await _userManager.FindByEmailAsync(dto.Email) != null)
            {
                throw new ConflictException("Email is already registered");
            }

            AppUser user = new AppUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Address = dto.Address
            };

            IdentityResult result =  await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                throw new BadRequestException(string.Join(" | ", result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, "User");

            return await IssueTokensAsync(user, TimeSpan.FromDays(1));
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                throw new UnauthorizedAccessException("Invalid Email or password");

            var lifetime = dto.RememberMe ? TimeSpan.FromDays(30) : TimeSpan.FromDays(1);
            return await IssueTokensAsync(user, lifetime);
        }

        public async Task<AuthResponseDto> RefreshAsync(string refreshToken)
        {
            var storedToken =await _uow.RefreshTokens.GetByTokenAsync(refreshToken);

            if (storedToken is null || storedToken.IsRevoked || storedToken.ExpiresAt <= DateTime.UtcNow)
                throw new UnauthorizedAccessException("Invalid refresh token");

            var user = await _userManager.FindByIdAsync(storedToken.UserId) ?? 
                throw new UnauthorizedAccessException("Invalid refresh token");

            var remaining = storedToken.ExpiresAt - DateTime.UtcNow;
            storedToken.IsRevoked = true;
            return await IssueTokensAsync(user, remaining);
        }

        public async Task LogoutAsync(string refreshToken)
        {
            var storedToken = await _uow.RefreshTokens.GetByTokenAsync(refreshToken);
            if (storedToken is null) return;

            storedToken.IsRevoked = true;
            await _uow.SaveChangesAsync();
        }

        public async Task ForgotPasswordAsync(string email)
        { 
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null) return;

            var old = await _uow.PasswordResetCodes.GetUnusedByUserIdAsync(user.Id);
            old.ForEach(c => c.IsUsed = true);

            var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

            await _uow.PasswordResetCodes.AddAsync(new PasswordResetCode
            {
                UserId = user.Id,
                CodeHash = Hash(code),
                ExpiresAt = DateTime.UtcNow.AddMinutes(10)
            });

            await _uow.SaveChangesAsync();
            await _email.SendAsync(user.Email!, "Your password reset code",
                       $"Your reset code is {code}. It expires in 10 minutes.");
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email)
                  ?? throw new BadRequestException("Invalid or expired code");

            var record = await _uow.PasswordResetCodes.GetLatestValidAsync(user.Id);

            if (record is null || record.CodeHash != Hash(dto.Code))
                throw new BadRequestException("Invalid or expired code");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
            if (!result.Succeeded)
                throw new BadRequestException(string.Join(" | ", result.Errors.Select(e => e.Description)));

            record.IsUsed = true;

            var tokens = await _uow.RefreshTokens.GetActiveByUserIdAsync(user.Id);
            tokens.ForEach(t => t.IsRevoked = true);

            await _uow.SaveChangesAsync();
        }

        // ---------------- Helpers ----------------
        private async Task<AuthResponseDto> IssueTokensAsync(AppUser user, TimeSpan refreshLifetime)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var (access, expires) = _tokens.CreateAccessToken(user, roles);

            var refresh = new RefreshToken
            {
                UserId = user.Id,
                Token = _tokens.GenerateRefreshToken(),
                ExpiresAt = DateTime.UtcNow.Add(refreshLifetime)
            };
            await _uow.RefreshTokens.AddAsync(refresh);
            await _uow.SaveChangesAsync();

            return new AuthResponseDto(access, refresh.Token, expires,
                new UserInfoDto(user.Id, user.FirstName, user.LastName, user.Email!, roles));
        }

        private static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }
}
