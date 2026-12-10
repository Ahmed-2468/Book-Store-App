namespace BookStoreApp.Repository.Interfaces
{
    public interface IUnitOfWork
    {
        IRefreshTokenRepository RefreshTokens { get; }
        IPasswordResetCodeRepository PasswordResetCodes { get; }

        Task<int> SaveChangesAsync();
    }
}
