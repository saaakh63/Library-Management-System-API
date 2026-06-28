using LibraryManagementSystem.Business.DTOs;
using LibraryManagementSystem.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BooksController : ControllerBase
    {
        private readonly BookService _bookService;

        public BooksController(BookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Librarian,Staff")]
        public async Task<IActionResult> GetAll()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Librarian,Staff")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
                return NotFound(new { message = $"Book with ID {id} not found" });

            return Ok(book);
        }

        [HttpGet("search/title")]
        [Authorize(Roles = "Admin,Librarian,Staff")]
        public async Task<IActionResult> SearchByTitle([FromQuery] string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest(new { message = "Title search term is required" });

            var books = await _bookService.SearchByTitleAsync(title);
            return Ok(books);
        }

        [HttpGet("search/author")]
        [Authorize(Roles = "Admin,Librarian,Staff")]
        public async Task<IActionResult> SearchByAuthor([FromQuery] string authorName)
        {
            if (string.IsNullOrWhiteSpace(authorName))
                return BadRequest(new { message = "Author name is required" });

            var books = await _bookService.SearchByAuthorAsync(authorName);
            return Ok(books);
        }

        [HttpGet("search/category/{categoryId}")]
        [Authorize(Roles = "Admin,Librarian,Staff")]
        public async Task<IActionResult> SearchByCategory(int categoryId)
        {
            var books = await _bookService.SearchByCategoryAsync(categoryId);
            return Ok(books);
        }

        [HttpGet("status/{status}")]
        [Authorize(Roles = "Admin,Librarian,Staff")]
        public async Task<IActionResult> GetByStatus(string status)
        {
            var books = await _bookService.GetBooksByStatusAsync(status);
            return Ok(books);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var book = await _bookService.CreateBookAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBookDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var book = await _bookService.UpdateBookAsync(id, dto);
            if (book == null)
                return NotFound(new { message = $"Book with ID {id} not found" });

            return Ok(book);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _bookService.DeleteBookAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Book with ID {id} not found" });

            return Ok(new { message = "Book deleted successfully" });
        }
    }
}
