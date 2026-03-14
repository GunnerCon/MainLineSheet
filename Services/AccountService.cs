using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MainLineSheet.Data;
using MainLineSheet.DTOs;
using MainLineSheet.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace MainLineSheet.Services
{
    public class AccountService
    {
        private readonly AppDBContext _context;
        private readonly JwtTokenService _jwt;

        public AccountService(AppDBContext context, JwtTokenService jwt)
        {
            _context = context;
            _jwt = jwt;
        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto dto)
        {
            // kiểm tra trùng username
            if (await _context.Accounts.AnyAsync(a => a.Username == dto.Username))
                return null;

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var account = new Account
            {
                Username = dto.Username,
                Password = hashedPassword,
                Role = dto.Role,
                FullName = dto.FullName ?? "",
                IsActive = true,
                PhoneNumber = dto.PhoneNumber ?? "",
                CreatedAt = TimeHelper.NowVietnam()
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            var (token, exp) = _jwt.GenerateToken(account.Id, account.Username, account.Role);

            return new AuthResponseDto
            {
                Id = account.Id,
                Username = account.Username,
                PhoneNumber = account.PhoneNumber,
                Role = account.Role,
                IsActive = account.IsActive,
                Token = token,
                ExpiresAt = exp,
                CreatedAt = account.CreatedAt,
            };
        }
        public async Task<IEnumerable<AccountReadDto>> GetAllAsync()
        {
            return await _context.Accounts
                .Select(a => new AccountReadDto
                {
                    Id = a.Id,
                    Username = a.Username,
                    Role = a.Role,
                    IsActive = a.IsActive,
                    PhoneNumber = a.PhoneNumber ?? "",
                    CreatedAt = a.CreatedAt,
                }).ToListAsync();
        }
        public async Task<AccountReadDto?> GetByIdAsync(int id)
        {
            var acc = await _context.Accounts.FindAsync(id);
            if (acc == null) return null;

            return new AccountReadDto
            {
                Id = acc.Id,
                Username = acc.Username,
                Role = acc.Role,
                IsActive = acc.IsActive,
                PhoneNumber = acc.PhoneNumber ?? "",
                CreatedAt = acc.CreatedAt,
            };
        }
        public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto dto)
        {
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Username == dto.Username);
            if (account == null || !account.IsActive)
                return null;

            if (!VerifyPassword(dto.Password, account.Password)) return null;

            // Kiem tra phien dang nhap
            var existingSeesion = await _context.UserSessions
                .Where(s => s.AccountId == account.Id)
                .ToListAsync();

            if (existingSeesion.Any())
            {
                _context.UserSessions.RemoveRange(existingSeesion);
                await _context.SaveChangesAsync();
            }

            // tao token moi
            var (token, exp) = _jwt.GenerateToken(account.Id, account.Username, account.Role);

            // Luu  phien dang nhap
            var session = new UserSession
            {
                AccountId = account.Id,
                Token = token,
                CreatedAt = TimeHelper.NowVietnam(),
                ExpiresAt = exp,
                DeviceInfo = dto.DeviceInfo
            };
            _context.UserSessions.Add(session);
            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                Id = account.Id,
                Username = account.Username,
                Role = account.Role,
                Token = token,
                PhoneNumber = account.PhoneNumber ?? "",
                ExpiresAt = session.ExpiresAt,
            };
        }
        public bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);

        }
        //Change password by admin
        public async Task<bool> ChangePasswordByAdminAsync(int accountId, string newPassword)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null) return false;

            // Hash mật khẩu mới
            account.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);

            await _context.SaveChangesAsync();
            return true;
        }
        //Change password by user
        public async Task<bool> ChangePasswordAsync(int accountId, ChangePasswordDto dto)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null) return false;

            // Kiểm tra mật khẩu hiện tại
            var isMatch = BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, account.Password);
            if (!isMatch) return false;

            // Cập nhật mật khẩu mới
            account.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var acc = await _context.Accounts.FindAsync(id);
            if (acc == null) return false;

            _context.Accounts.Remove(acc);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> LogoutAsync(string token)
        {
            var session = await _context.UserSessions
                .FirstOrDefaultAsync(s => s.Token == token);

            if (session == null) return false;

            _context.UserSessions.Remove(session);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ValidateTokenAsync(string token)
        {
            var session = await _context.UserSessions
                .FirstOrDefaultAsync(s => s.Token == token);
            if (session == null) return false;

            return true;
        }
        public async Task<bool> UpdateAsync(int id, AccountUpdateDto dto)
        {
            var acc = await _context.Accounts.FindAsync(id);
            if (acc == null) return false;

            acc.Role = dto.Role ?? acc.Role;
            acc.IsActive = dto.IsActive ?? acc.IsActive;
            acc.PhoneNumber = dto.PhoneNumber ?? "";
            acc.IsActive = dto.IsActive ?? true;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}