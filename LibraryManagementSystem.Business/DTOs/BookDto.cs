using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Business.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string? Edition { get; set; }
        public string? Language { get; set; }
        public int? PublicationYear { get; set; }
        public string? Summary { get; set; }
        public string? CoverImage { get; set; }
        public string Status { get; set; } = string.Empty;
        public string PublisherName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public List<string> Authors { get; set; } = new List<string>();
    }

    public class CreateBookDto
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(300)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN is required")]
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

        [Required]
        public int PublisherId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        // List of author IDs
        public List<int> AuthorIds { get; set; } = new List<int>();
    }

    public class UpdateBookDto
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(300)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Edition { get; set; }

        [MaxLength(50)]
        public string? Language { get; set; }

        public int? PublicationYear { get; set; }

        [MaxLength(1000)]
        public string? Summary { get; set; }

        [MaxLength(500)]
        public string? CoverImage { get; set; }

        [Required]
        public int PublisherId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public List<int> AuthorIds { get; set; } = new List<int>();
    }
}
