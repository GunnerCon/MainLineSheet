using System.Collections.Generic;
using System.Threading.Tasks;
using MainLineSheet.DTOs;
using MainLineSheet.Models;
using MainLineSheet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MainLineSheet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly AccountService _service;

        public AccountController(AccountService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AccountReadDto>> Register(RegisterRequestDto dto)
        {
            var result = await _service.RegisterAsync(dto);
            if (result == null) return BadRequest("Registration failed.");
            return Ok(result);
        }

        [Authorize]
        [HttpGet("check-auth")]
        public IActionResult CheckAuth()
        {
            return Ok("✅ Token hợp lệ!");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AccountReadDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AccountReadDto>> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            try
            {
                var result = await _service.LoginAsync(dto);
                if (result == null) return Unauthorized("Invalid username or password.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AccountUpdateDto dto)
        {
            var success = await _service.UpdateAsync(id, dto);
            if (!success) return NotFound();
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("change-password-by-admin")]
        public async Task<IActionResult> ChangePasswordByAdmin(ChangePasswordByAdminDto dto)
        {
            var success = await _service.ChangePasswordByAdminAsync(dto.AccountId, dto.NewPassword);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var accountId = int.Parse(User.FindFirst("uid")?.Value);

            var success = await _service.ChangePasswordAsync(accountId, dto);
            if (!success) return BadRequest("Mật khẩu hiện tại không đúng.");

            return Ok(new { Message = "Đổi mật khẩu thành công" });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            // Lấy token từ header Authorization
            var authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return Unauthorized("Missing or invalid Authorization header.");

            var token = authHeader.Substring("Bearer ".Length).Trim();

            var result = await _service.LogoutAsync(token);
            if (!result) return NotFound("Session not found or already logged out.");

            var isStillValid = await _service.ValidateTokenAsync(token);

            return Ok(new
            {
                message = "Logged out successfully.",
                clearAuthorization = true
            });
        }
    }
}