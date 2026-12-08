namespace BookStoreApp.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = default!;      // #123456
        public string UserId { get; set; } = default!;
        public AppUser User { get; set; } = default!;
        public OrderStatus Status { get; set; } = OrderStatus.InProgress;
        public string ShippingAddress { get; set; } = default!; 
        public string? CouponCode { get; set; }

        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<OrderItem> Items { get; set; } = new();
        public Payment? Payment { get; set; }
    }
}
