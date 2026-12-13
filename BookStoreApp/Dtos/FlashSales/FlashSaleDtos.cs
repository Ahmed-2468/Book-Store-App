using System.ComponentModel.DataAnnotations;

namespace BookStoreApp.Dtos.FlashSales;

public class FlashSaleUpsertDto
{
    [Range(1, int.MaxValue)] public int BookId { get; set; }
    [Range(0.01, 100000)] public decimal SalePrice { get; set; }
    [Range(1, 100000)] public int StockLimit { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
}

public record FlashSaleDto(
    int Id, int BookId, string Title, string Author, string ImageUrl,
    decimal OriginalPrice, decimal SalePrice, int DiscountPercent,
    int StockLimit, int Sold, int Remaining,
    DateTime StartAt, DateTime EndAt, int SecondsLeft);

public record ActiveFlashSalesDto(DateTime ServerTime, IReadOnlyList<FlashSaleDto> Items);

public record FlashSaleAdminDto(
    int Id, int BookId, string BookTitle, decimal RegularPrice, decimal SalePrice,
    int StockLimit, int Sold, int Remaining, DateTime StartAt, DateTime EndAt, string Status);