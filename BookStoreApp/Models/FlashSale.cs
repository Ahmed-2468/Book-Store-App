namespace BookStoreApp.Models
{
    public class FlashSale
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; } = default!;
        public decimal SalePrice { get; set; }
        public int StockLimit { get; set; }
        public int Sold { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
    }
}
