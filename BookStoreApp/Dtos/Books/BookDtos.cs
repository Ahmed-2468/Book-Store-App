using System.ComponentModel.DataAnnotations;

namespace BookStoreApp.Dtos.Books
{
    // ---------- Query ----------
    public class BookQueryParams
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public int? PublisherId { get; set; }
        public int? Year { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SortBy { get; set; }      // newest | price_asc | price_desc | rating | year
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }

    // ---------- Output ----------
    public record BookListDto(
        int Id, string Title, string Description, string Author, int Year,
        string ImageUrl, decimal Price, decimal DiscountPercent, string? DiscountCode,
        decimal FinalPrice, bool FreeShipping, double Rating, int ReviewsCount,
        bool IsBestSeller, bool InStock);

    public record BookDetailsDto(
        int Id, string Title, string Description, string Author, int Year, string Asin,
        string ImageUrl, decimal Price, decimal DiscountPercent, string? DiscountCode,
        decimal FinalPrice, bool FreeShipping, double Rating, int ReviewsCount,
        bool IsBestSeller, int Stock, int CategoryId, string CategoryName,
        int? PublisherId, string? PublisherName);

    public record CategoryDto(int Id, string Name, int BooksCount);
    public record PublisherDto(int Id, string Name);
    public record BookFiltersDto(
        int TotalBooks, IReadOnlyList<CategoryDto> Categories,
        IReadOnlyList<PublisherDto> Publishers, IReadOnlyList<int> Years);

    // ---------- Admin input ----------
    public class BookUpsertDto
    {
        [Required, MaxLength(20)] public string Asin { get; set; } = default!;
        [Required, MaxLength(200)] public string Author { get; set; } = default!;
        [Range(1000, 2100)] public int Year { get; set; }
        [Range(0.01, 100000)] public decimal Price { get; set; }
        [Range(0, 100)] public decimal DiscountPercent { get; set; }
        [MaxLength(30)] public string? DiscountCode { get; set; }
        [Range(0, int.MaxValue)] public int Stock { get; set; }
        [Required, MaxLength(500)] public string ImageUrl { get; set; } = default!;
        public bool IsBestSeller { get; set; }
        public bool FreeShipping { get; set; }
        [Range(1, int.MaxValue)] public int CategoryId { get; set; }
        public int? PublisherId { get; set; }

        [Required, MaxLength(250)] public string TitleEn { get; set; } = default!;
        [Required, MaxLength(250)] public string TitleAr { get; set; } = default!;
        [MaxLength(2000)] public string? DescriptionEn { get; set; }
        [MaxLength(2000)] public string? DescriptionAr { get; set; }
    }
}
