using LibraryManagementSystem.Business.DTOs;
using LibraryManagementSystem.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BorrowController : ControllerBase
    {
        private readonly BorrowService _borrowService;

        public BorrowController(BorrowService borrowService)
        {
            _borrowService = borrowService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> GetAll()
        {
            var transactions = await _borrowService.GetAllTransactionsAsync();
            return Ok(transactions);
        }

        [HttpGet("member/{memberId}")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> GetMemberBorrows(int memberId)
        {
            var transactions = await _borrowService.GetMemberBorrowsAsync(memberId);
            return Ok(transactions);
        }

        [HttpGet("overdue")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> GetOverdue()
        {
            var overdueList = await _borrowService.GetOverdueTransactionsAsync();
            return Ok(overdueList);
        }

        [HttpPost("borrow")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> BorrowBook([FromBody] BorrowRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, message, transaction) = await _borrowService.BorrowBookAsync(dto);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message, data = transaction });
        }

        [HttpPost("return")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> ReturnBook([FromBody] ReturnBookDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, message, transaction) = await _borrowService.ReturnBookAsync(dto);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message, data = transaction });
        }
    }
}
