namespace BookStoreApp.Models
{
    public class Publisher
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public List<Book> Books { get; set; } = new();
    }
}
