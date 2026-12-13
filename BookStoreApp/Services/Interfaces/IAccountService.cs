using BookStoreApp.Dtos.Account;

namespace BookStoreApp.Services.Interfaces
{
    public interface IAccountService
    {
        Task<ProfileDto> GetProfileAsync(string userId);
        Task<ProfileDto> UpdateProfileAsync(string userId, UpdateProfileDto dto);
        Task ChangePasswordAsync(string userId, ChangePasswordDto dto);
    }
}
