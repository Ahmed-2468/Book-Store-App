namespace BookStoreApp.Models
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string UserId { get; set; } = default!;   
        public string Token { get; set; } = default!;    
        public DateTime ExpiresAt { get; set; }        
        public bool IsRevoked { get; set; }
    }
}
