using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using MainLineSheet.Services; // nơi bạn đã tạo AuthService

namespace MainLineSheet.Middleware
{
    public class TokenValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public TokenValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, AuthService authService)
        {
            var authHeader = context.Request.Headers["Authorization"].ToString();

            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();
                var isValid = await authService.ValidateTokenAsync(token);

                if (!isValid)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Token đã bị logout hoặc không hợp lệ.");
                    return;
                }
            }

            await _next(context);
        }
    }
}
