// This is a join table for the many-to-many relationship between Book and Author

namespace LibraryManagementSystem.Data.Models
{
    public class BookAuthor
    {
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;
    }
}
