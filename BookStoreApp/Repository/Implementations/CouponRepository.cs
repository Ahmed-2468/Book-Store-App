using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApp.Repository.Implementations;

public class CouponRepository : GenericRepository<Coupon>, ICouponRepository
{
    public CouponRepository(AppDbContext context) : base(context) { }

    public Task<Coupon?> GetByCodeAsync(string code) =>
        _context.Coupons.FirstOrDefaultAsync(c => c.Code == code);
    public async Task<bool> TryIncrementUsageAsync(int couponId) =>
    await _context.Coupons
        .Where(c => c.Id == couponId
                 && c.IsActive
                 && (c.ExpiresAt == null || c.ExpiresAt > DateTime.UtcNow)
                 && (c.MaxUses == null || c.UsedCount < c.MaxUses))
        .ExecuteUpdateAsync(s => s.SetProperty(c => c.UsedCount, c => c.UsedCount + 1)) == 1;

    public async Task DecrementUsageAsync(int couponId) =>
        await _context.Coupons
            .Where(c => c.Id == couponId && c.UsedCount > 0)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.UsedCount, c => c.UsedCount - 1));
}