namespace BookStoreApp.Models
{
    public class Wishlist
    {
        public string UserId { get; set; } = default!;
        public int BookId { get; set; }
        public Book Book { get; set; } = default!;
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
