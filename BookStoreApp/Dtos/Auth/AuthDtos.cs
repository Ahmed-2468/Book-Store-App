using System.ComponentModel.DataAnnotations;

namespace BookStoreApp.Dtos.Auth
{
    public class RegisterDto
    {
        [Required, MaxLength(50)] public string FirstName { get; set; } = default!;
        [Required, MaxLength(50)] public string LastName { get; set; } = default!;
        
        [Required, EmailAddress] public string Email { get; set; } = default!;

        [Required, MinLength(8), DataType(DataType.Password)]
        public string Password { get; set; } = default!;

        [Required, DataType(DataType.Password), Compare(nameof(Password))] 
        public string ConfirmPassword { get; set; } = default!;

        [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the terms")]
        public bool AgreeTerms { get; set; }
        public string Address { get; set; } = default!;
    }
    public class LoginDto
    {
        [Required, EmailAddress] public string Email { get; set; } = default!;
        [Required, DataType(DataType.Password)] public string Password { get; set; } = default!;
        public bool RememberMe { get; set; }
    }
    public class RefreshTokenDto
    {
        [Required] public string RefreshToken { get; set; } = default!;
    }
    public class ForgotPasswordDto
    {
        [Required, EmailAddress] public string Email { get; set; } = default!;
    }
    public class ResetPasswordDto
    {
        [Required, EmailAddress] public string Email { get; set; } = default!;
        [Required] public string Code { get; set; } = default!;
        [Required, MinLength(8)] public string NewPassword { get; set; } = default!;
        [Required, Compare(nameof(NewPassword))] public string ConfirmPassword { get; set; } = default!;
    }
    public record UserInfoDto(string Id, string FirstName, string LastName, string Email, IList<string> Roles);

    public record AuthResponseDto(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt, UserInfoDto User);
}
