using BookStoreApp.Models;

namespace BookStoreApp.Repository.Interfaces;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<IReadOnlyList<CategoryWithCount>> GetAllWithBookCountAsync();
}