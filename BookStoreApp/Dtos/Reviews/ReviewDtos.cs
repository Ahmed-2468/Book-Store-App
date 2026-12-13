using BookStoreApp.Dtos.Common;
using System.ComponentModel.DataAnnotations;

namespace BookStoreApp.Dtos.Reviews;

public class ReviewInputDto
{
    [Range(1, 5)] public int Rating { get; set; }
    [MaxLength(1000)] public string? Comment { get; set; }
}

public class ReviewQueryParams
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public record ReviewDto(
    int Id, int BookId, string UserName, int Rating,
    string? Comment, DateTime CreatedAt, bool IsMine);

public record ReviewSummaryDto(double Average, int Count, IReadOnlyDictionary<int, int> Distribution);

public record ReviewsPageDto(ReviewSummaryDto Summary, PagedResult<ReviewDto> Reviews);

public record ReviewStatusDto(bool HasPurchased, bool HasReviewed, bool CanReview);