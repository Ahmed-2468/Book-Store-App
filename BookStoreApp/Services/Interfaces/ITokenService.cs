using BookStoreApp.Models;

namespace BookStoreApp.Services.Interfaces
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) CreateAccessToken(AppUser user, IList<string> roles);
        string GenerateRefreshToken();
    }
}
