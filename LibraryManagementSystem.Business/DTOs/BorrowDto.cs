using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Business.DTOs
{
    public class BorrowRequestDto
    {
        [Required(ErrorMessage = "Book ID is required")]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Member ID is required")]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Due date is required")]
        public DateTime DueDate { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }
    }

    public class ReturnBookDto
    {
        [Required(ErrorMessage = "Transaction ID is required")]
        public int TransactionId { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }
    }

    public class BorrowTransactionDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string BookISBN { get; set; } = string.Empty;
        public int MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; }
        public string? Notes { get; set; }
        public bool IsOverdue => !IsReturned && DueDate < DateTime.Now;
    }
}
