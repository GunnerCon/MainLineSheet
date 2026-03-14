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
    public class APTController : ControllerBase
    {
        private readonly APTService _service;
        private readonly AccountService _accountService;
        private readonly HistoryStatusService _historyStatusService;
        private readonly IConfiguration _configuration;

        public APTController(APTService service, 
                             AccountService accountService,
                             HistoryStatusService historyStatusService,
                             IConfiguration configuration)
        {
            _service = service;
            _accountService = accountService;
            _configuration = configuration;
            _historyStatusService = historyStatusService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] APTCreateDto dto)
        {
            var accountId = int.Parse(User.FindFirst("uid")?.Value);
            if (accountId == 0) return Unauthorized("Invalid user");

            var created = await _service.CreateAsync(dto, accountId);
            if (created == null) return Ok(new { message = "Không tìm thấy dữ liệu "});
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, APT apt)
        {
            var updated = await _service.UpdateAsync(id, apt);
            if (updated == null) StatusCode(402, new { success = false, message = "Đã xảy ra lỗi nội bộ." });
            return Ok(updated);
        }

        [HttpPut("status/{id}")]
        public async Task<ActionResult<APT>> UpdateStatus (int id)
        {
            var accountId = int.Parse(User.FindFirst("uid")?.Value);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var apt = await _service.GetByIdAsync(id);

            if(string.IsNullOrEmpty(role)) return Unauthorized("Khong xac dinh duoc vai tro??");

            var account = await _accountService.GetByIdAsync(accountId);
            if (account == null) return BadRequest("Tài khoản không tồn tại");

            var newStatus = role + "Done";

            var updatedAPT = await _historyStatusService.CreateAsync(accountId, id, newStatus, "APT");
            if (updatedAPT == null) return BadRequest("Không thể tạo lịch sử thay đổi trạng thái");

            var result = await _service.UpdateStatusAsync(id, newStatus);
            if (result == null) return Ok(new { success = false, message = "Không tìm thấy dữ liệu" });

            return Ok(result);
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
