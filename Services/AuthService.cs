using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using pakyvalniMaterialuApi.Data;
using pakyvalniMaterialuApi.DTOs;
using pakyvalniMaterialuApi.Models;

namespace pakyvalniMaterialuApi.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<(AuthResponseDto Response, string RefreshToken)> RegisterAsync(RegisterRequestDto dto)
    {
        var normalizedEmail = NormalizeEmail(dto.Email);
        var exists = await _context.Users.AnyAsync(u => u.Email == normalizedEmail);

        if (exists)
        {
            throw new InvalidOperationException("Користувач із таким email вже існує.");
        }

        var user = new User
        {
            Email = normalizedEmail,
            PasswordHash = PasswordHasher.Hash(dto.Password),
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim(),
            Role = UserRoles.Client
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return await CreateSessionAsync(user);
    }

    public async Task<(AuthResponseDto Response, string RefreshToken)> LoginAsync(LoginRequestDto dto, bool adminOnly = false)
    {
        var normalizedEmail = NormalizeEmail(dto.Email);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);

        if (user == null || !PasswordHasher.Verify(dto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Невірний email або пароль.");
        }

        if (adminOnly && user.Role != UserRoles.Admin)
        {
            throw new UnauthorizedAccessException("Цей вхід доступний лише для адміністратора.");
        }

        return await CreateSessionAsync(user);
    }

    public async Task<(string AccessToken, string RefreshToken)> RefreshAsync(string refreshToken)
    {
        var refreshTokenHash = PasswordHasher.HashToken(refreshToken);
        var user = await _context.Users.FirstOrDefaultAsync(u =>
            u.RefreshTokenHash == refreshTokenHash &&
            u.RefreshTokenExpiresAt != null &&
            u.RefreshTokenExpiresAt > DateTime.UtcNow);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Сесію не знайдено.");
        }

        var nextRefreshToken = GenerateRefreshToken();
        user.RefreshTokenHash = PasswordHasher.HashToken(nextRefreshToken);
        user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(14);
        await _context.SaveChangesAsync();

        return (CreateAccessToken(user), nextRefreshToken);
    }

    public async Task<UserDto?> GetUserAsync(string userId)
    {
        var user = await _context.Users.FindAsync(userId);
        return user == null ? null : MapUser(user);
    }

    public async Task LogoutAsync(string userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return;
        }

        user.RefreshTokenHash = null;
        user.RefreshTokenExpiresAt = null;
        await _context.SaveChangesAsync();
    }

    private async Task<(AuthResponseDto Response, string RefreshToken)> CreateSessionAsync(User user)
    {
        var refreshToken = GenerateRefreshToken();
        user.RefreshTokenHash = PasswordHasher.HashToken(refreshToken);
        user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(14);
        await _context.SaveChangesAsync();

        return (new AuthResponseDto
        {
            AccessToken = CreateAccessToken(user),
            User = MapUser(user)
        }, refreshToken);
    }

    private string CreateAccessToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(GetJwtSecret()));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("firstName", user.FirstName),
            new Claim("lastName", user.LastName),
            new Claim("phone", user.Phone ?? string.Empty)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "SafePack",
            audience: _configuration["Jwt:Audience"] ?? "SafePackShop",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GetJwtSecret()
    {
        return _configuration["Jwt:Secret"] ?? "dev-only-secret-for-safepack-local-auth-change-before-production";
    }

    private static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private static UserDto MapUser(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Phone = user.Phone,
            Role = user.Role
        };
    }
}
