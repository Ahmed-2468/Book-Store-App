using BookStoreApp.Dtos.FlashSales;
using BookStoreApp.Exceptions;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using BookStoreApp.Services.Interfaces;

namespace BookStoreApp.Services.Implementations;

public class FlashSaleService : IFlashSaleService
{
    private readonly IUnitOfWork _uow;
    private readonly IPricingService _pricing;

    public FlashSaleService(IUnitOfWork uow, IPricingService pricing)
    {
        _uow = uow;
        _pricing = pricing;
    }

    // ---------------- Public ----------------
    public async Task<ActiveFlashSalesDto> GetActiveAsync(string lang)
    {
        var now = DateTime.UtcNow;
        var sales = await _uow.FlashSales.GetActiveWithBooksAsync();

        var items = sales.Select(s =>
        {
            var original = _pricing.GetUnitPrice(s.Book);
            var percent = original > 0 ? (int)Math.Round((1 - s.SalePrice / original) * 100) : 0;

            return new FlashSaleDto(
                s.Id, s.BookId, Title(s.Book, lang), s.Book.Author, s.Book.ImageUrl,
                original, s.SalePrice, percent,
                s.StockLimit, s.Sold, s.StockLimit - s.Sold,
                s.StartAt, s.EndAt, (int)Math.Max(0, (s.EndAt - now).TotalSeconds));
        }).ToList();

        return new ActiveFlashSalesDto(now, items);
    }

    // ---------------- Admin ----------------
    public async Task<IReadOnlyList<FlashSaleAdminDto>> GetAllAsync(string lang)
    {
        var now = DateTime.UtcNow;
        return (await _uow.FlashSales.GetAllWithBooksAsync())
            .Select(s => ToAdminDto(s, lang, now)).ToList();
    }

    public async Task<FlashSaleAdminDto> CreateAsync(FlashSaleUpsertDto dto, string lang)
    {
        var book = await _uow.Books.GetByIdAsync(dto.BookId)
                   ?? throw new NotFoundException("Book not found");

        var start = ToUtc(dto.StartAt);
        var end = ToUtc(dto.EndAt);

        if (end <= DateTime.UtcNow)
            throw new BadRequestException("End time must be in the future");

        await ValidateAsync(book, dto.SalePrice, dto.StockLimit, start, end, null, 0);

        var sale = new FlashSale
        {
            BookId = dto.BookId,
            SalePrice = dto.SalePrice,
            StockLimit = dto.StockLimit,
            Sold = 0,
            StartAt = start,
            EndAt = end
        };

        await _uow.FlashSales.AddAsync(sale);
        await _uow.SaveChangesAsync();

        var saved = await _uow.FlashSales.GetWithBookAsync(sale.Id);
        return ToAdminDto(saved!, lang, DateTime.UtcNow);
    }

    public async Task<FlashSaleAdminDto> UpdateAsync(int id, FlashSaleUpsertDto dto, string lang)
    {
        var sale = await _uow.FlashSales.GetWithBookAsync(id)
                   ?? throw new NotFoundException("Flash sale not found");

        if (dto.BookId != sale.BookId)
            throw new BadRequestException("The book of a flash sale can't be changed");

        var start = ToUtc(dto.StartAt);
        var end = ToUtc(dto.EndAt);

        await ValidateAsync(sale.Book, dto.SalePrice, dto.StockLimit, start, end, sale.Id, sale.Sold);

        sale.SalePrice = dto.SalePrice;
        sale.StockLimit = dto.StockLimit;
        sale.StartAt = start;
        sale.EndAt = end;

        await _uow.SaveChangesAsync();
        return ToAdminDto(sale, lang, DateTime.UtcNow);
    }

    public async Task DeleteAsync(int id)
    {
        var sale = await _uow.FlashSales.GetByIdAsync(id)
                   ?? throw new NotFoundException("Flash sale not found");

        if (sale.Sold > 0)
            throw new ConflictException(
                "This flash sale already has sales. End it instead by setting its end time to now");

        _uow.FlashSales.Delete(sale);
        await _uow.SaveChangesAsync();
    }

    // ---------------- Helpers ----------------
    private async Task ValidateAsync(
        Book book, decimal salePrice, int stockLimit,
        DateTime start, DateTime end, int? excludeId, int currentSold)
    {
        if (end <= start)
            throw new BadRequestException("End time must be after start time");

        var regular = _pricing.GetUnitPrice(book);
        if (salePrice >= regular)
            throw new BadRequestException($"Sale price must be lower than the current price ({regular})");

        if (stockLimit > book.Stock)
            throw new BadRequestException($"Flash sale quantity can't exceed the book's stock ({book.Stock})");

        if (stockLimit < currentSold)
            throw new BadRequestException($"Quantity can't be less than what's already sold ({currentSold})");

        if (await _uow.FlashSales.HasOverlapAsync(book.Id, start, end, excludeId))
            throw new ConflictException("This book already has a flash sale in that period");
    }

    private static DateTime ToUtc(DateTime d) => d.Kind switch
    {
        DateTimeKind.Utc => d,
        DateTimeKind.Local => d.ToUniversalTime(),
        _ => DateTime.SpecifyKind(d, DateTimeKind.Utc)
    };

    private static string Title(Book b, string lang) =>
        (b.Translations.FirstOrDefault(t => t.Lang == lang) ?? b.Translations.FirstOrDefault())?.Title ?? "";

    private static string StatusOf(FlashSale s, DateTime now) =>
        s.Sold >= s.StockLimit ? "SoldOut"
        : now < s.StartAt ? "Upcoming"
        : now >= s.EndAt ? "Ended"
        : "Active";

    private FlashSaleAdminDto ToAdminDto(FlashSale s, string lang, DateTime now) =>
        new(s.Id, s.BookId, Title(s.Book, lang), _pricing.GetUnitPrice(s.Book), s.SalePrice,
            s.StockLimit, s.Sold, s.StockLimit - s.Sold, s.StartAt, s.EndAt, StatusOf(s, now));
}