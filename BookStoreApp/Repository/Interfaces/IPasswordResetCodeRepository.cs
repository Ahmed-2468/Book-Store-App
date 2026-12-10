using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;

namespace BookStoreApp.Repository.Interfaces;

public interface IPasswordResetCodeRepository : IGenericRepository<PasswordResetCode>
{
    Task<List<PasswordResetCode>> GetUnusedByUserIdAsync(string userId);
    Task<PasswordResetCode?> GetLatestValidAsync(string userId);
}