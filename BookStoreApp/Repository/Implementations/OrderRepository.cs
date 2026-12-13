using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApp.Repository.Implementations;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext db) : base(db) { }

    public async Task<(IReadOnlyList<Order> Items, int Total)> GetPagedAsync(
        string? userId, OrderStatus? status, int page, int pageSize)
    {
        IQueryable<Order> q = _context.Orders.AsNoTracking().Include(o => o.Items);

        if (userId is null) q = q.Include(o => o.User);          // admins need customer names
        else q = q.Where(o => o.UserId == userId);

        if (status.HasValue) q = q.Where(o => o.Status == status);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(o => o.CreatedAt)
                           .Skip((page - 1) * pageSize).Take(pageSize)
                           .ToListAsync();
        return (items, total);
    }

    public Task<Order?> GetDetailsAsync(int id, string? userId = null)
    {
        IQueryable<Order> q = _context.Orders
            .Include(o => o.Items).ThenInclude(i => i.Book).ThenInclude(b => b.Translations)
            .Include(o => o.Payment)
            .AsSplitQuery();

        if (userId is not null) q = q.Where(o => o.UserId == userId);   // user can only view their own orders  

        return q.FirstOrDefaultAsync(o => o.Id == id);
    }

    public Task<bool> OrderNumberExistsAsync(string orderNumber) =>
        _context.Orders.AnyAsync(o => o.OrderNumber == orderNumber);
}