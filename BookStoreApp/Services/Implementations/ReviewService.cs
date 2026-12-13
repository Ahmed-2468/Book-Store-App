using BookStoreApp.Dtos.Common;
using BookStoreApp.Dtos.Reviews;
using BookStoreApp.Exceptions;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using BookStoreApp.Services.Interfaces;

namespace BookStoreApp.Services.Implementations;

public class ReviewService : IReviewService
{
    // Set it to false during the trial if you don't want to place a completed order every time.
    private static readonly bool RequirePurchase = true;

    private readonly IUnitOfWork _uow;
    public ReviewService(IUnitOfWork uow) => _uow = uow;

    // ---------------- Read ----------------
    public async Task<ReviewsPageDto> GetByBookAsync(int bookId, ReviewQueryParams p, string? currentUserId)
    {
        await EnsureBookExistsAsync(bookId);

        var page = Math.Max(1, p.Page);
        var size = Math.Clamp(p.PageSize, 1, 50);

        var (items, total) = await _uow.Reviews.GetPagedByBookAsync(bookId, page, size);
        var (average, count) = await _uow.Reviews.GetStatsAsync(bookId);
        var distribution = await _uow.Reviews.GetDistributionAsync(bookId);

        var summary = new ReviewSummaryDto(Math.Round(average, 1), count, distribution);
        var dtos = items.Select(r => ToDto(r, currentUserId)).ToList();

        return new ReviewsPageDto(summary, new PagedResult<ReviewDto>(dtos, total, page, size));
    }

    public async Task<ReviewStatusDto> GetStatusAsync(string userId, int bookId)
    {
        await EnsureBookExistsAsync(bookId);

        var purchased = await _uow.Reviews.HasPurchasedAsync(userId, bookId);
        var reviewed = await _uow.Reviews.GetByUserAndBookAsync(userId, bookId) is not null;

        return new ReviewStatusDto(purchased, reviewed, !reviewed && (!RequirePurchase || purchased));
    }

    // ---------------- Create ----------------
    public async Task<ReviewDto> CreateAsync(string userId, int bookId, ReviewInputDto dto)
    {
        await EnsureBookExistsAsync(bookId);

        if (RequirePurchase && !await _uow.Reviews.HasPurchasedAsync(userId, bookId))
            throw new ForbiddenException("You can only review books you have purchased and received");

        if (await _uow.Reviews.GetByUserAndBookAsync(userId, bookId) is not null)
            throw new ConflictException("You have already reviewed this book. You can edit your review instead");

        var review = new Review
        {
            UserId = userId,
            BookId = bookId,
            Rating = dto.Rating,
            Comment = Clean(dto.Comment)
        };

        await _uow.BeginTransactionAsync();
        try
        {
            await _uow.Reviews.AddAsync(review);
            await _uow.SaveChangesAsync();

            await RecalculateAsync(bookId);

            await _uow.CommitAsync();
        }
        catch
        {
            await _uow.RollbackAsync();
            throw;
        }

        var saved = await _uow.Reviews.GetWithUserAsync(review.Id);
        return ToDto(saved!, userId);
    }

    // ---------------- Update ----------------
    public async Task<ReviewDto> UpdateAsync(string userId, int reviewId, ReviewInputDto dto)
    {
        var review = await _uow.Reviews.GetWithUserAsync(reviewId);

        // The same response if it's not there or not yours (we don't disclose the existence of people's ratings).
        if (review is null || review.UserId != userId)
            throw new NotFoundException("Review not found");

        review.Rating = dto.Rating;
        review.Comment = Clean(dto.Comment);

        await _uow.BeginTransactionAsync();
        try
        {
            await _uow.SaveChangesAsync();
            await RecalculateAsync(review.BookId);
            await _uow.CommitAsync();
        }
        catch
        {
            await _uow.RollbackAsync();
            throw;
        }

        return ToDto(review, userId);
    }

    // ---------------- Delete ----------------
    public async Task DeleteAsync(string userId, bool isAdmin, int reviewId)
    {
        var review = await _uow.Reviews.GetByIdAsync(reviewId)
                     ?? throw new NotFoundException("Review not found");

        if (review.UserId != userId && !isAdmin)
            throw new NotFoundException("Review not found");

        var bookId = review.BookId;

        await _uow.BeginTransactionAsync();
        try
        {
            _uow.Reviews.Delete(review);
            await _uow.SaveChangesAsync();
            await RecalculateAsync(bookId);
            await _uow.CommitAsync();
        }
        catch
        {
            await _uow.RollbackAsync();
            throw;
        }
    }

    // ---------------- Helpers ----------------
    private async Task EnsureBookExistsAsync(int bookId)
    {
        if (await _uow.Books.GetByIdAsync(bookId) is null)
            throw new NotFoundException("Book not found");
    }

    // The rating is recalculated from the Reviews table (you must call after SaveChanges for the rating itself).
    private async Task RecalculateAsync(int bookId)
    {
        var (average, count) = await _uow.Reviews.GetStatsAsync(bookId);
        var book = await _uow.Books.GetByIdAsync(bookId)
                   ?? throw new NotFoundException("Book not found");

        book.RatingAverage = Math.Round(average, 1);
        book.ReviewsCount = count;

        await _uow.SaveChangesAsync();
    }

    private static string? Clean(string? comment) =>
        string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();

    private static string DisplayName(AppUser u)
    {
        var last = string.IsNullOrWhiteSpace(u.LastName) ? "" : $" {u.LastName.Trim()[0]}.";
        return $"{u.FirstName}{last}".Trim();
    }

    private static ReviewDto ToDto(Review r, string? currentUserId) =>
        new(r.Id, r.BookId, DisplayName(r.User), r.Rating, r.Comment, r.CreatedAt,
            currentUserId is not null && r.UserId == currentUserId);
}