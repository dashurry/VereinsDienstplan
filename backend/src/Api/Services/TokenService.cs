using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Domain.Entities;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Api.Services;

public sealed class TokenService(IConfiguration configuration)
{
    private readonly IConfigurationSection _jwt = configuration.GetSection("Jwt");

    public string GenerateAccessToken(Member member)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new Dictionary<string, object>
        {
            [JwtRegisteredClaimNames.Sub] = member.Id.ToString(),
            [JwtRegisteredClaimNames.Email] = member.Email,
            ["isAdmin"] = member.IsAdmin.ToString().ToLowerInvariant()
        };

        var expirationMinutes = int.Parse(_jwt["AccessTokenExpirationMinutes"] ?? "15");

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(JwtRegisteredClaimNames.Sub, member.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, member.Email),
                new Claim("isAdmin", member.IsAdmin.ToString().ToLowerInvariant())
            ]),
            Expires = DateTime.UtcNow.AddMinutes(expirationMinutes),
            Issuer = _jwt["Issuer"],
            Audience = _jwt["Audience"],
            SigningCredentials = credentials
        };

        var handler = new JsonWebTokenHandler();
        return handler.CreateToken(descriptor);
    }

    public string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }

    public static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }

    public DateTime GetRefreshTokenExpiration()
    {
        var days = int.Parse(_jwt["RefreshTokenExpirationDays"] ?? "7");
        return DateTime.UtcNow.AddDays(days);
    }

    public DateTime GetAccessTokenExpiration()
    {
        var minutes = int.Parse(_jwt["AccessTokenExpirationMinutes"] ?? "15");
        return DateTime.UtcNow.AddMinutes(minutes);
    }
}
