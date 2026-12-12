using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Backend.Models;

namespace Backend.Auth;

public interface IAuthService
{
    string HashPassword(User user, string password);
    bool VerifyPassword(User user, string password);
    string GenerateJwtToken(User user);
}

public class AuthService : IAuthService
{
    private readonly IConfiguration _config;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthService(IConfiguration config)
    {
        _config = config;
    }

    public string HashPassword(User user, string password)
    {
        return _hasher.HashPassword(user, password);
    }

    public bool VerifyPassword(User user, string password)
    {
        if (string.IsNullOrEmpty(user.PasswordHash)) return false;
        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded;
    }

    public string GenerateJwtToken(User user)
    {
        var jwtKey = _config["Jwt:Key"] ?? "SecretKeyForCourseProjectMfcQueueSystem2026SecureKey!";
        var issuer = _config["Jwt:Issuer"] ?? "MfcQueueApi";
        var audience = _config["Jwt:Audience"] ?? "MfcQueueClient";

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Login),
            new("fullName", user.FullName),
            new(ClaimTypes.Role, user.Role)
        };

        if (user.WindowNumber.HasValue)
        {
            claims.Add(new Claim("windowNumber", user.WindowNumber.Value.ToString()));
        }

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
