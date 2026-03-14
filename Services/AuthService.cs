using MainLineSheet.Data;
using MainLineSheet.Models;
using MainLineSheet.Data;
using Microsoft.EntityFrameworkCore;

namespace MainLineSheet.Services
{
    public class AuthService
    {
        private readonly AppDBContext _context;
        public AuthService(AppDBContext context)
        {
            _context = context;
        }
        public async Task<bool> ValidateTokenAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return false;

            var session = await _context.UserSessions
                .FirstOrDefaultAsync(s => s.Token == token);

            return session != null;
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
    }
}