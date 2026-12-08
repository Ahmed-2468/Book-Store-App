namespace BookStoreApp.Models
{
    public class BookTranslation
    {

        public int Id { get; set; }
        public int BookId { get; set; }
        public string Lang { get; set; } = "en";   // en | ar
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;

    }
}
