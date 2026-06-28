using LibraryManagementSystem.Business.DTOs;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Business.Services
{
    public class PublisherService
    {
        private readonly AppDbContext _context;

        public PublisherService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<PublisherDto>> GetAllPublishersAsync()
        {
            var publishers = await _context.Publishers
                .Include(p => p.Books)
                .ToListAsync();

            return publishers.Select(p => MapToDto(p)).ToList();
        }

        public async Task<PublisherDto?> GetPublisherByIdAsync(int id)
        {
            var publisher = await _context.Publishers
                .Include(p => p.Books)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (publisher == null) return null;
            return MapToDto(publisher);
        }

        public async Task<PublisherDto> CreatePublisherAsync(CreatePublisherDto dto)
        {
            var publisher = new Publisher
            {
                Name = dto.Name,
                Address = dto.Address,
                Email = dto.Email,
                Phone = dto.Phone
            };

            _context.Publishers.Add(publisher);
            await _context.SaveChangesAsync();
            return MapToDto(publisher);
        }

        public async Task<PublisherDto?> UpdatePublisherAsync(int id, CreatePublisherDto dto)
        {
            var publisher = await _context.Publishers.FindAsync(id);
            if (publisher == null) return null;

            publisher.Name = dto.Name;
            publisher.Address = dto.Address;
            publisher.Email = dto.Email;
            publisher.Phone = dto.Phone;

            await _context.SaveChangesAsync();
            return MapToDto(publisher);
        }

        public async Task<bool> DeletePublisherAsync(int id)
        {
            var publisher = await _context.Publishers.FindAsync(id);
            if (publisher == null) return false;

            _context.Publishers.Remove(publisher);
            await _context.SaveChangesAsync();
            return true;
        }

        private PublisherDto MapToDto(Publisher publisher)
        {
            return new PublisherDto
            {
                Id = publisher.Id,
                Name = publisher.Name,
                Address = publisher.Address,
                Email = publisher.Email,
                Phone = publisher.Phone,
                BookCount = publisher.Books?.Count ?? 0
            };
        }
    }
}
