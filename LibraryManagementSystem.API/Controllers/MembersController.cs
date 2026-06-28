using LibraryManagementSystem.Business.DTOs;
using LibraryManagementSystem.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MembersController : ControllerBase
    {
        private readonly MemberService _memberService;

        public MembersController(MemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Librarian,Staff")]
        public async Task<IActionResult> GetAll()
        {
            var members = await _memberService.GetAllMembersAsync();
            return Ok(members);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Librarian,Staff")]
        public async Task<IActionResult> GetById(int id)
        {
            var member = await _memberService.GetMemberByIdAsync(id);
            if (member == null)
                return NotFound(new { message = $"Member with ID {id} not found" });

            return Ok(member);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> Create([FromBody] CreateMemberDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var member = await _memberService.CreateMemberAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMemberDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var member = await _memberService.UpdateMemberAsync(id, dto);
            if (member == null)
                return NotFound(new { message = $"Member with ID {id} not found" });

            return Ok(member);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _memberService.DeleteMemberAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Member with ID {id} not found" });

            return Ok(new { message = "Member deleted successfully" });
        }
    }
}
