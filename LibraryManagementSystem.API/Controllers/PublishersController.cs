using LibraryManagementSystem.Business.DTOs;
using LibraryManagementSystem.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PublishersController : ControllerBase
    {
        private readonly PublisherService _publisherService;

        public PublishersController(PublisherService publisherService)
        {
            _publisherService = publisherService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Librarian,Staff")]
        public async Task<IActionResult> GetAll()
        {
            var publishers = await _publisherService.GetAllPublishersAsync();
            return Ok(publishers);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Librarian,Staff")]
        public async Task<IActionResult> GetById(int id)
        {
            var publisher = await _publisherService.GetPublisherByIdAsync(id);
            if (publisher == null)
                return NotFound(new { message = $"Publisher with ID {id} not found" });

            return Ok(publisher);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> Create([FromBody] CreatePublisherDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var publisher = await _publisherService.CreatePublisherAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = publisher.Id }, publisher);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> Update(int id, [FromBody] CreatePublisherDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var publisher = await _publisherService.UpdatePublisherAsync(id, dto);
            if (publisher == null)
                return NotFound(new { message = $"Publisher with ID {id} not found" });

            return Ok(publisher);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _publisherService.DeletePublisherAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Publisher with ID {id} not found" });

            return Ok(new { message = "Publisher deleted successfully" });
        }
    }
}
