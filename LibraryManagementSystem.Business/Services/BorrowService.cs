using LibraryManagementSystem.Business.DTOs;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Business.Services
{
    public class BorrowService
    {
        private readonly AppDbContext _context;

        public BorrowService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<BorrowTransactionDto>> GetAllTransactionsAsync()
        {
            var transactions = await _context.BorrowTransactions
                .Include(bt => bt.Book)
                .Include(bt => bt.Member)
                .ToListAsync();

            return transactions.Select(bt => MapToDto(bt)).ToList();
        }

        public async Task<List<BorrowTransactionDto>> GetMemberBorrowsAsync(int memberId)
        {
            var transactions = await _context.BorrowTransactions
                .Include(bt => bt.Book)
                .Include(bt => bt.Member)
                .Where(bt => bt.MemberId == memberId)
                .ToListAsync();

            return transactions.Select(bt => MapToDto(bt)).ToList();
        }

        public async Task<(bool success, string message, BorrowTransactionDto? transaction)> BorrowBookAsync(BorrowRequestDto dto)
        {
            var book = await _context.Books.FindAsync(dto.BookId);
            if (book == null)
                return (false, "Book not found", null);

            if (book.Status == BookStatus.Out)
                return (false, "Book is currently not available", null);

            var member = await _context.Members.FindAsync(dto.MemberId);
            if (member == null)
                return (false, "Member not found", null);

            if (!member.IsActive)
                return (false, "Member account is not active", null);

            var hasOverdue = await _context.BorrowTransactions
                .AnyAsync(bt => bt.MemberId == dto.MemberId && !bt.IsReturned && bt.DueDate < DateTime.Now);

            if (hasOverdue)
                return (false, "Member has overdue books. Please return them first.", null);

            var transaction = new BorrowTransaction
            {
                BookId = dto.BookId,
                MemberId = dto.MemberId,
                BorrowDate = DateTime.Now,
                DueDate = dto.DueDate,
                IsReturned = false,
                Notes = dto.Notes
            };

            book.Status = BookStatus.Out;

            _context.BorrowTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            var created = await _context.BorrowTransactions
                .Include(bt => bt.Book)
                .Include(bt => bt.Member)
                .FirstAsync(bt => bt.Id == transaction.Id);

            return (true, "Book borrowed successfully", MapToDto(created));
        }

        public async Task<(bool success, string message, BorrowTransactionDto? transaction)> ReturnBookAsync(ReturnBookDto dto)
        {
            var transaction = await _context.BorrowTransactions
                .Include(bt => bt.Book)
                .Include(bt => bt.Member)
                .FirstOrDefaultAsync(bt => bt.Id == dto.TransactionId);

            if (transaction == null)
                return (false, "Transaction not found", null);

            if (transaction.IsReturned)
                return (false, "Book was already returned", null);

            transaction.IsReturned = true;
            transaction.ReturnDate = DateTime.Now;

            if (!string.IsNullOrEmpty(dto.Notes))
                transaction.Notes = dto.Notes;

            transaction.Book.Status = BookStatus.In;

            await _context.SaveChangesAsync();

            return (true, "Book returned successfully", MapToDto(transaction));
        }

        public async Task<List<BorrowTransactionDto>> GetOverdueTransactionsAsync()
        {
            var overdueList = await _context.BorrowTransactions
                .Include(bt => bt.Book)
                .Include(bt => bt.Member)
                .Where(bt => !bt.IsReturned && bt.DueDate < DateTime.Now)
                .ToListAsync();

            return overdueList.Select(bt => MapToDto(bt)).ToList();
        }

        private BorrowTransactionDto MapToDto(BorrowTransaction bt)
        {
            return new BorrowTransactionDto
            {
                Id = bt.Id,
                BookId = bt.BookId,
                BookTitle = bt.Book?.Title ?? "",
                BookISBN = bt.Book?.ISBN ?? "",
                MemberId = bt.MemberId,
                MemberName = bt.Member != null ? $"{bt.Member.FirstName} {bt.Member.LastName}" : "",
                BorrowDate = bt.BorrowDate,
                DueDate = bt.DueDate,
                ReturnDate = bt.ReturnDate,
                IsReturned = bt.IsReturned,
                Notes = bt.Notes
            };
        }
    }
}
