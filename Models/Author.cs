namespace Silaghi_Tania_lab2.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string AuthorName { get; set; }
        public ICollection<Book>? Books { get; set; }

    }
}
