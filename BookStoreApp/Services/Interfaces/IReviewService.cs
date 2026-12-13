using BookStoreApp.Dtos.Reviews;

namespace BookStoreApp.Services.Interfaces;

public interface IReviewService
{
    Task<ReviewsPageDto> GetByBookAsync(int bookId, ReviewQueryParams p, string? currentUserId);
    Task<ReviewStatusDto> GetStatusAsync(string userId, int bookId);
    Task<ReviewDto> CreateAsync(string userId, int bookId, ReviewInputDto dto);
    Task<ReviewDto> UpdateAsync(string userId, int reviewId, ReviewInputDto dto);
    Task DeleteAsync(string userId, bool isAdmin, int reviewId);
}