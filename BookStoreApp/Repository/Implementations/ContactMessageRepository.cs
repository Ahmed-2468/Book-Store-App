using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApp.Repository.Implementations;

public class ContactMessageRepository : GenericRepository<ContactMessage>, IContactMessageRepository
{
    public ContactMessageRepository(AppDbContext context) : base(context) { }

    public async Task<(IReadOnlyList<ContactMessage> Items, int Total)> GetPagedAsync(
        bool? isRead, int page, int pageSize)
    {
        var q = _context.ContactMessages.AsNoTracking().AsQueryable();

        if (isRead.HasValue) q = q.Where(m => m.IsRead == isRead.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(m => m.CreatedAt)
                           .Skip((page - 1) * pageSize).Take(pageSize)
                           .ToListAsync();
        return (items, total);
    }

    public Task<int> CountUnreadAsync() => _context.ContactMessages.CountAsync(m => !m.IsRead);
}