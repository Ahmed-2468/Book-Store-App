namespace BookStoreApp.Models
{
    public class Coupon
    {
        public int Id { get; set; }
        public string Code { get; set; } = default!;
        public decimal DiscountPercentage { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public int? MaxUses { get; set; }
        public int UsedCount { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
