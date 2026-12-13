using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreApp.Repository.Implementations;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<CategoryWithCount>> GetAllWithBookCountAsync() =>
        await _context.Categories.AsNoTracking()
            .Select(c => new CategoryWithCount(c.Id, c.NameEn, c.NameAr, c.Books.Count))
            .ToListAsync();
}