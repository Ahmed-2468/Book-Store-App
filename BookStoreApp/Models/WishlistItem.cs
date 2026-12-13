namespace BookStoreApp.Models
{
    public class WishlistItem
    {
        public string UserId { get; set; } = default!;
        public int BookId { get; set; }
        public Book Book { get; set; } = default!;
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
