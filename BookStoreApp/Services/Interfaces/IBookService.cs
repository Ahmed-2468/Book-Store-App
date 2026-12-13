using BookStoreApp.Dtos.Books;
using BookStoreApp.Dtos.Common;

namespace BookStoreApp.Services.Interfaces;

public interface IBookService
{
    Task<PagedResult<BookListDto>> GetBooksAsync(BookQueryParams p, string lang);
    Task<BookDetailsDto> GetByIdAsync(int id, string lang);
    Task<IReadOnlyList<BookListDto>> GetBestSellersAsync(string lang, int take = 8);
    Task<IReadOnlyList<BookListDto>> GetRecommendedAsync(string lang, int take = 8);
    Task<BookFiltersDto> GetFiltersAsync(string lang);

    // Admin
    Task<BookDetailsDto> CreateAsync(BookUpsertDto dto, string lang);
    Task<BookDetailsDto> UpdateAsync(int id, BookUpsertDto dto, string lang);
    Task DeleteAsync(int id);
}