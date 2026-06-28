using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Data.Models
{
    public class Publisher
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        // Navigation
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
