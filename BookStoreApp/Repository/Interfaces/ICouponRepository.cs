using BookStoreApp.Models;

namespace BookStoreApp.Repository.Interfaces;

public interface ICouponRepository : IGenericRepository<Coupon>
{
    Task<Coupon?> GetByCodeAsync(string code);
    Task<bool> TryIncrementUsageAsync(int couponId);
    Task DecrementUsageAsync(int couponId);
}