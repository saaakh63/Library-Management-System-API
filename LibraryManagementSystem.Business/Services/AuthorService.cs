using LibraryManagementSystem.Business.DTOs;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Business.Services
{
    public class AuthorService
    {
        private readonly AppDbContext _context;

        public AuthorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AuthorDto>> GetAllAuthorsAsync()
        {
            var authors = await _context.Authors.ToListAsync();
            return authors.Select(a => MapToDto(a)).ToList();
        }

        public async Task<AuthorDto?> GetAuthorByIdAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null) return null;
            return MapToDto(author);
        }

        public async Task<AuthorDto> CreateAuthorAsync(CreateAuthorDto dto)
        {
            var author = new Author
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Bio = dto.Bio,
                Nationality = dto.Nationality
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return MapToDto(author);
        }

        public async Task<AuthorDto?> UpdateAuthorAsync(int id, CreateAuthorDto dto)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null) return null;

            author.FirstName = dto.FirstName;
            author.LastName = dto.LastName;
            author.Bio = dto.Bio;
            author.Nationality = dto.Nationality;

            await _context.SaveChangesAsync();
            return MapToDto(author);
        }

        public async Task<bool> DeleteAuthorAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null) return false;

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return true;
        }

        private AuthorDto MapToDto(Author author)
        {
            return new AuthorDto
            {
                Id = author.Id,
                FirstName = author.FirstName,
                LastName = author.LastName,
                Bio = author.Bio,
                Nationality = author.Nationality
            };
        }
    }
}
