namespace BookStoreApp.Models
{
    public class PasswordResetCode
    {
        public int Id { get; set; }
        public string UserId { get; set; } = default!;
        public string CodeHash { get; set; } = default!;
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
    }
}
