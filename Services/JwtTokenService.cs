using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

public class JwtTokenService
{
    private readonly string _secretKey;
    private readonly string _issuer;
    private readonly string _audience;

    public JwtTokenService()
    {
        _secretKey = Environment.GetEnvironmentVariable("JWT__KEY") ?? "your-very-strong-secret-key-at-least-32-chars-mainline";
        _issuer = "MainLineSheet";
        _audience = "MainLineSheetClient";

        if (_secretKey.Length < 32)
        {
            throw new InvalidOperationException("JWT_KEY must be at least 32 characters long for HS256.");
        }
    }

    public (string token, DateTime expiresAt) GenerateToken(int userId, string username, string role, int exiryMinutes = 1440)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim("uid", userId.ToString()),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = TimeHelper.NowVietnam().AddMinutes(exiryMinutes);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}