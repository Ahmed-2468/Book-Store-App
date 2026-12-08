namespace BookStoreApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Author { get; set; } = default!;
        public int Year { get; set; }                         // Filter Year
        public string Asin { get; set; } = default!;          // ASIN in cart
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }          
        public string? DiscountCode { get; set; }             
        public int Stock { get; set; }
        public string ImageUrl { get; set; } = default!;
        public bool IsBestSeller { get; set; }
        public bool FreeShipping { get; set; }                // Free Shipping Today
        public double RatingAverage { get; set; }             // Rate: 4.5
        public int ReviewsCount { get; set; }                 // (210 Review)

        public int CategoryId { get; set; }
        public Category Category { get; set; } = default!;
        public int? PublisherId { get; set; }
        public Publisher? Publisher { get; set; }

        public List<BookTranslation> Translations { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
    }
}
