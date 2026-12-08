namespace BookStoreApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string NameEn { get; set; } = default!;
        public string NameAr { get; set; } = default!;
        public List<Book> Books { get; set; } = new();
    }
}
