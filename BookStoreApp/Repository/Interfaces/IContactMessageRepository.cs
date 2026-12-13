using BookStoreApp.Models;

namespace BookStoreApp.Repository.Interfaces;

public interface IContactMessageRepository : IGenericRepository<ContactMessage>
{
    Task<(IReadOnlyList<ContactMessage> Items, int Total)> GetPagedAsync(bool? isRead, int page, int pageSize);
    Task<int> CountUnreadAsync();
}