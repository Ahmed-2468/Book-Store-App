namespace BookStoreApp.Models
{
    public class Review
    {
        public int Id { get; set; }
        public string UserId { get; set; } = default!;
        public AppUser User { get; set; } = default!;
        public int BookId { get; set; }
        public Book Book { get; set; } = default!;
        public int Rating { get; set; }            // 1..5
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
