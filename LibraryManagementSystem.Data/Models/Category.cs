using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Data.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Description { get; set; }

        // For parent-child hierarchy
        public int? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }

        // Sub-categories
        public List<Category> SubCategories { get; set; } = new List<Category>();

        // Navigation
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
