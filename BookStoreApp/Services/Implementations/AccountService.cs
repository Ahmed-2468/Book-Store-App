using BookStoreApp.Dtos.Account;
using BookStoreApp.Exceptions;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BookStoreApp.Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IUnitOfWork _uow;

        public AccountService(UserManager<AppUser> userManager, IUnitOfWork uow)
        {
            _userManager = userManager;
            _uow = uow;
        }

        public async Task<ProfileDto> GetProfileAsync(string userId)
            => ToDto(await GetUserAsync(userId));

        public async Task<ProfileDto> UpdateProfileAsync(string userId, UpdateProfileDto dto)
        {
            var user = await GetUserAsync(userId);

            user.FirstName = dto.FirstName.Trim();
            user.LastName = dto.LastName.Trim();
            user.PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim();
            user.Address = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim();

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new BadRequestException(string.Join(" | ", result.Errors.Select(e => e.Description)));

            return ToDto(user);
        }

        public async Task ChangePasswordAsync(string userId, ChangePasswordDto dto)
        {
            var user = await GetUserAsync(userId);

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                throw new BadRequestException(string.Join(" | ", result.Errors.Select(e => e.Description)));

            // اخرج اليوزر من كل الأجهزة
            var tokens = await _uow.RefreshTokens.GetActiveByUserIdAsync(user.Id);
            tokens.ForEach(t => t.IsRevoked = true);
            await _uow.SaveChangesAsync();
        }

        // ---------- Helpers ----------
        private async Task<AppUser> GetUserAsync(string userId) =>
            await _userManager.FindByIdAsync(userId)
            ?? throw new NotFoundException("User not found");

        private static ProfileDto ToDto(AppUser u) =>
            new(u.Id, u.FirstName, u.LastName, u.Email!, u.PhoneNumber, u.Address, u.AvatarUrl);
    }
}
