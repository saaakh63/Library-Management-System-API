using LibraryManagementSystem.Business.DTOs;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Business.Services
{
    public class MemberService
    {
        private readonly AppDbContext _context;

        public MemberService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MemberDto>> GetAllMembersAsync()
        {
            var members = await _context.Members
                .Include(m => m.BorrowTransactions)
                .ToListAsync();

            return members.Select(m => MapToDto(m)).ToList();
        }

        public async Task<MemberDto?> GetMemberByIdAsync(int id)
        {
            var member = await _context.Members
                .Include(m => m.BorrowTransactions)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null) return null;
            return MapToDto(member);
        }

        public async Task<MemberDto> CreateMemberAsync(CreateMemberDto dto)
        {
            var member = new Member
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                MembershipDate = DateTime.Now,
                IsActive = true
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return MapToDto(member);
        }

        public async Task<MemberDto?> UpdateMemberAsync(int id, UpdateMemberDto dto)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return null;

            member.FirstName = dto.FirstName;
            member.LastName = dto.LastName;
            if (!string.IsNullOrEmpty(dto.Email))
                member.Email = dto.Email;
            member.Phone = dto.Phone;
            member.Address = dto.Address;
            member.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return MapToDto(member);
        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return false;

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
            return true;
        }

        private MemberDto MapToDto(Member member)
        {
            return new MemberDto
            {
                Id = member.Id,
                FirstName = member.FirstName,
                LastName = member.LastName,
                Email = member.Email,
                Phone = member.Phone,
                Address = member.Address,
                MembershipDate = member.MembershipDate,
                IsActive = member.IsActive,
                TotalBorrows = member.BorrowTransactions?.Count ?? 0
            };
        }
    }
}
