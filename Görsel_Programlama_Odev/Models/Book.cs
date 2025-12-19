namespace Görsel_Programlama_Odev.Models
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; } = string.Empty;
        public int AuthorID { get; set; }
        public int? CategoryID { get; set; }
        public int PublicationYear { get; set; }
        public int TotalStock { get; set; }
        public int AvailableStock { get; set; }
        public string? ShelfLocation { get; set; }
        public string? Summary { get; set; }
        public string? ISBN { get; set; }

        // Navigation properties for display
        public string? AuthorName { get; set; }
        public string? CategoryName { get; set; }
    }
}
