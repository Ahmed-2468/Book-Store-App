using BookStoreApp.Dtos.Books;
using BookStoreApp.Dtos.Common;
using BookStoreApp.Exceptions;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using BookStoreApp.Services.Interfaces;

namespace BookStoreApp.Services.Implementations;

public class BookService : IBookService
{
    private readonly IUnitOfWork _uow;
    public BookService(IUnitOfWork uow) => _uow = uow;

    // ---------------- Public ----------------
    public async Task<PagedResult<BookListDto>> GetBooksAsync(BookQueryParams p, string lang)
    {
        var page = Math.Max(1, p.Page);
        var size = Math.Clamp(p.PageSize, 1, 50);

        var filter = new BookFilter(p.Search, p.CategoryId, p.PublisherId, p.Year,
                                    p.MinPrice, p.MaxPrice, p.SortBy, page, size);

        var (items, total) = await _uow.Books.SearchAsync(filter);
        return new PagedResult<BookListDto>(items.Select(b => ToListDto(b, lang)).ToList(), total, page, size);
    }

    public async Task<BookDetailsDto> GetByIdAsync(int id, string lang)
    {
        var book = await _uow.Books.GetWithDetailsAsync(id)
                   ?? throw new NotFoundException("Book not found");
        return ToDetailsDto(book, lang);
    }

    public async Task<IReadOnlyList<BookListDto>> GetBestSellersAsync(string lang, int take = 8) =>
        (await _uow.Books.GetBestSellersAsync(Math.Clamp(take, 1, 20)))
            .Select(b => ToListDto(b, lang)).ToList();

    public async Task<IReadOnlyList<BookListDto>> GetRecommendedAsync(string lang, int take = 8) =>
        (await _uow.Books.GetTopRatedAsync(Math.Clamp(take, 1, 20)))
            .Select(b => ToListDto(b, lang)).ToList();

    public async Task<BookFiltersDto> GetFiltersAsync(string lang)
    {
        var categories = (await _uow.Categories.GetAllWithBookCountAsync())
            .Select(c => new CategoryDto(c.Id, lang == "ar" ? c.NameAr : c.NameEn, c.BooksCount))
            .OrderBy(c => c.Name).ToList();

        var publishers = (await _uow.Publishers.GetAllAsync())
            .Select(p => new PublisherDto(p.Id, p.Name))
            .OrderBy(p => p.Name).ToList();

        var years = await _uow.Books.GetYearsAsync();

        return new BookFiltersDto(categories.Sum(c => c.BooksCount), categories, publishers, years);
    }

    // ---------------- Admin ----------------
    public async Task<BookDetailsDto> CreateAsync(BookUpsertDto dto, string lang)
    {
        await ValidateAsync(dto, null);

        var book = new Book();
        Apply(book, dto);

        await _uow.Books.AddAsync(book);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(book.Id, lang);
    }

    public async Task<BookDetailsDto> UpdateAsync(int id, BookUpsertDto dto, string lang)
    {
        var book = await _uow.Books.GetWithDetailsAsync(id)
                   ?? throw new NotFoundException("Book not found");

        await ValidateAsync(dto, id);
        Apply(book, dto);

        await _uow.SaveChangesAsync();
        return await GetByIdAsync(id, lang);
    }

    public async Task DeleteAsync(int id)
    {
        var book = await _uow.Books.GetByIdAsync(id)
                   ?? throw new NotFoundException("Book not found");

        if (await _uow.Books.IsInAnyOrderAsync(id))
            throw new ConflictException("This book is part of existing orders and can't be deleted");

        _uow.Books.Delete(book);
        await _uow.SaveChangesAsync();
    }

    // ---------------- Helpers ----------------
    private async Task ValidateAsync(BookUpsertDto dto, int? bookId)
    {
        if (await _uow.Books.AsinExistsAsync(dto.Asin, bookId))
            throw new ConflictException("A book with this ASIN already exists");

        if (await _uow.Categories.GetByIdAsync(dto.CategoryId) is null)
            throw new NotFoundException("Category not found");

        if (dto.PublisherId.HasValue && await _uow.Publishers.GetByIdAsync(dto.PublisherId.Value) is null)
            throw new NotFoundException("Publisher not found");
    }

    private static void Apply(Book b, BookUpsertDto dto)
    {
        b.Asin = dto.Asin.Trim();
        b.Author = dto.Author.Trim();
        b.Year = dto.Year;
        b.Price = dto.Price;
        b.DiscountPercent = dto.DiscountPercent;
        b.DiscountCode = string.IsNullOrWhiteSpace(dto.DiscountCode) ? null : dto.DiscountCode.Trim();
        b.Stock = dto.Stock;
        b.ImageUrl = dto.ImageUrl.Trim();
        b.IsBestSeller = dto.IsBestSeller;
        b.FreeShipping = dto.FreeShipping;
        b.CategoryId = dto.CategoryId;
        b.PublisherId = dto.PublisherId;

        UpsertTranslation(b, "en", dto.TitleEn, dto.DescriptionEn);
        UpsertTranslation(b, "ar", dto.TitleAr, dto.DescriptionAr);
    }

    private static void UpsertTranslation(Book b, string lang, string title, string? description)
    {
        var t = b.Translations.FirstOrDefault(x => x.Lang == lang);
        if (t is null)
            b.Translations.Add(new BookTranslation { Lang = lang, Title = title.Trim(), Description = description?.Trim() ?? "" });
        else
        {
            t.Title = title.Trim();
            t.Description = description?.Trim() ?? "";
        }
    }

    private static BookTranslation? Pick(Book b, string lang) =>
        b.Translations.FirstOrDefault(t => t.Lang == lang) ?? b.Translations.FirstOrDefault();

    private static decimal FinalPrice(Book b) =>
        Math.Round(b.Price * (1 - b.DiscountPercent / 100m), 2);

    private static BookListDto ToListDto(Book b, string lang)
    {
        var t = Pick(b, lang);
        return new BookListDto(
            b.Id, t?.Title ?? "", t?.Description ?? "", b.Author, b.Year, b.ImageUrl,
            b.Price, b.DiscountPercent, b.DiscountCode, FinalPrice(b), b.FreeShipping,
            b.RatingAverage, b.ReviewsCount, b.IsBestSeller, b.Stock > 0);
    }

    private static BookDetailsDto ToDetailsDto(Book b, string lang)
    {
        var t = Pick(b, lang);
        return new BookDetailsDto(
            b.Id, t?.Title ?? "", t?.Description ?? "", b.Author, b.Year, b.Asin, b.ImageUrl,
            b.Price, b.DiscountPercent, b.DiscountCode, FinalPrice(b), b.FreeShipping,
            b.RatingAverage, b.ReviewsCount, b.IsBestSeller, b.Stock,
            b.CategoryId, lang == "ar" ? b.Category.NameAr : b.Category.NameEn,
            b.PublisherId, b.Publisher?.Name);
    }
}