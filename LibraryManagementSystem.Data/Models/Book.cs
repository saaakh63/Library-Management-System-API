using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Data.Models
{
    public enum BookStatus
    {
        In,
        Out
    }

    public class Book
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(300)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string ISBN { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Edition { get; set; }

        [MaxLength(50)]
        public string? Language { get; set; }

        public int? PublicationYear { get; set; }

        [MaxLength(1000)]
        public string? Summary { get; set; }

        [MaxLength(500)]
        public string? CoverImage { get; set; }

        public BookStatus Status { get; set; } = BookStatus.In;

        // Foreign Keys
        public int PublisherId { get; set; }
        public Publisher Publisher { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        // Many-to-many Authors
        public List<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();

        // Borrow transactions
        public List<BorrowTransaction> BorrowTransactions { get; set; } = new List<BorrowTransaction>();
    }
}
