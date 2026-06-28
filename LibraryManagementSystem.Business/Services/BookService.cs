using LibraryManagementSystem.Business.DTOs;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Business.Services
{
    public class BookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<BookDto>> GetAllBooksAsync()
        {
            var books = await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .ToListAsync();

            return books.Select(b => MapToDto(b)).ToList();
        }

        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            var book = await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
                return null;

            return MapToDto(book);
        }

        public async Task<List<BookDto>> SearchByTitleAsync(string title)
        {
            var books = await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Where(b => b.Title.Contains(title))
                .ToListAsync();

            return books.Select(b => MapToDto(b)).ToList();
        }

        public async Task<List<BookDto>> SearchByAuthorAsync(string authorName)
        {
            var books = await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Where(b => b.BookAuthors.Any(ba =>
                    (ba.Author.FirstName + " " + ba.Author.LastName).Contains(authorName)))
                .ToListAsync();

            return books.Select(b => MapToDto(b)).ToList();
        }

        public async Task<List<BookDto>> SearchByCategoryAsync(int categoryId)
        {
            var books = await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Where(b => b.CategoryId == categoryId)
                .ToListAsync();

            return books.Select(b => MapToDto(b)).ToList();
        }

        public async Task<List<BookDto>> GetBooksByStatusAsync(string status)
        {
            if (!Enum.TryParse<BookStatus>(status, true, out var bookStatus))
                return new List<BookDto>();

            var books = await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Where(b => b.Status == bookStatus)
                .ToListAsync();

            return books.Select(b => MapToDto(b)).ToList();
        }

        public async Task<BookDto> CreateBookAsync(CreateBookDto dto)
        {
            var book = new Book
            {
                Title = dto.Title,
                ISBN = dto.ISBN,
                Edition = dto.Edition,
                Language = dto.Language,
                PublicationYear = dto.PublicationYear,
                Summary = dto.Summary,
                CoverImage = dto.CoverImage,
                Status = BookStatus.In,
                PublisherId = dto.PublisherId,
                CategoryId = dto.CategoryId
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            foreach (var authorId in dto.AuthorIds)
            {
                _context.BookAuthors.Add(new BookAuthor { BookId = book.Id, AuthorId = authorId });
            }
            await _context.SaveChangesAsync();

            var createdBook = await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .FirstAsync(b => b.Id == book.Id);

            return MapToDto(createdBook);
        }

        public async Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto dto)
        {
            var book = await _context.Books
                .Include(b => b.BookAuthors)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
                return null;

            book.Title = dto.Title;
            book.Edition = dto.Edition;
            book.Language = dto.Language;
            book.PublicationYear = dto.PublicationYear;
            book.Summary = dto.Summary;
            book.CoverImage = dto.CoverImage;
            book.PublisherId = dto.PublisherId;
            book.CategoryId = dto.CategoryId;

            _context.BookAuthors.RemoveRange(book.BookAuthors);
            foreach (var authorId in dto.AuthorIds)
            {
                _context.BookAuthors.Add(new BookAuthor { BookId = book.Id, AuthorId = authorId });
            }

            await _context.SaveChangesAsync();

            var updatedBook = await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .FirstAsync(b => b.Id == book.Id);

            return MapToDto(updatedBook);
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return false;

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }

        private BookDto MapToDto(Book book)
        {
            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                Edition = book.Edition,
                Language = book.Language,
                PublicationYear = book.PublicationYear,
                Summary = book.Summary,
                CoverImage = book.CoverImage,
                Status = book.Status.ToString(),
                PublisherName = book.Publisher?.Name ?? "",
                CategoryName = book.Category?.Name ?? "",
                Authors = book.BookAuthors?
                    .Select(ba => $"{ba.Author.FirstName} {ba.Author.LastName}")
                    .ToList() ?? new List<string>()
            };
        }
    }
}
