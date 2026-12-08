namespace BookStoreApp.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public string UserId { get; set; } = default!;
        public string? CouponCode { get; set; }
        public List<CartItem> Items { get; set; } = new();
    }
}
