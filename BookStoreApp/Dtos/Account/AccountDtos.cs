using System.ComponentModel.DataAnnotations;

namespace BookStoreApp.Dtos.Account
{

    public record ProfileDto(
        string Id,
        string FirstName,
        string LastName,
        string Email,
        string? PhoneNumber,
        string? Address,
        string? AvatarUrl);

    public class UpdateProfileDto
    {
        [Required, MaxLength(50)] public string FirstName { get; set; } = default!;
        [Required, MaxLength(50)] public string LastName { get; set; } = default!;
        [Phone, MaxLength(20)] public string? PhoneNumber { get; set; }
        [MaxLength(300)] public string? Address { get; set; }
    }

    public class ChangePasswordDto
    {
        [Required] public string CurrentPassword { get; set; } = default!;
        [Required, MinLength(8)] public string NewPassword { get; set; } = default!;
        [Required, Compare(nameof(NewPassword))] public string ConfirmPassword { get; set; } = default!;
    }
}
