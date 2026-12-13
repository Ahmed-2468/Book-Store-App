namespace BookStoreApp.Repository.Interfaces;

public record BookFilter(
string? Search, int? CategoryId, int? PublisherId, int? Year,
decimal? MinPrice, decimal? MaxPrice, string? SortBy, int Page, int PageSize);

public record CategoryWithCount(int Id, string NameEn, string NameAr, int BooksCount);
