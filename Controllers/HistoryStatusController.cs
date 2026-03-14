using MainLineSheet.DTOs;
using MainLineSheet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace MainLineSheet.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class HistoryStatusController : ControllerBase
    {
        private readonly HistoryStatusService _service;

        public HistoryStatusController(HistoryStatusService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var history = await _service.GetByIdAsync(id);
            if (history == null) return NotFound();
            return Ok(history);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var deleted = await _service.DeleteByIdAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
