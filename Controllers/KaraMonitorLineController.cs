using System.Security.Claims;
using MainLineSheet.DTOs;
using MainLineSheet.Models;
using MainLineSheet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MainLineSheet.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class KaraMonitorLineController : ControllerBase
    {
        private readonly KaraMonitorLineService _service;
        private readonly AccountService _accountService;
        private readonly HistoryStatusService _historyStatusService;

        public KaraMonitorLineController(KaraMonitorLineService service, 
                                         AccountService accountService,
                                         HistoryStatusService historyStatusService)
        {
            _service = service;
            _accountService = accountService;
            _historyStatusService = historyStatusService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lines = await _service.GetAllAsync();
            return Ok(lines);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var line = await _service.GetByIdAsync(id);
            if (line == null) return NotFound();
            return Ok(line);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] KaraMonitorLineCreateDto dto)
        {
            var accountId = int.Parse(User.FindFirst("uid")?.Value);
            if (accountId == 0) return Unauthorized("Invalid user");

            var created = await _service.CreateAsync(dto, accountId);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);

        }

        [HttpPut("status/{id}")]
        public async Task<ActionResult<APT>> UpdateStatus(int id)
        {
            var accountId = int.Parse(User.FindFirst("uid")?.Value);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var apt = await _service.GetByIdAsync(id);

            if (string.IsNullOrEmpty(role)) return Unauthorized("Khong xac dinh duoc vai tro??");

            var account = await _accountService.GetByIdAsync(accountId);
            if (account == null) return BadRequest("Tài khoản không tồn tại");

            var newStatus = role + "Done";

            var updatedKara = await _historyStatusService.CreateAsync(accountId, id, newStatus, "KaraMonitorLine");
            if (updatedKara == null) return BadRequest("Không thể tạo lịch sử thay đổi trạng thái");

            var result = await _service.UpdateStatusAsync(id, newStatus);
            if (result == null) return Ok(new { success = false, message = "Không tìm thấy dữ liệu" });

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, KaraMonitorLine line)
        {
            var updated = await _service.UpdateAsync(id, line);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return StatusCode(402, new { success = false, message = "Đã xảy ra lỗi nội bộ." });
            return StatusCode(204, new { success = false, message = "Đã xóa thành công !!!!" });
        }
    }
}
