using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ExpenseTracker.Api.Services;

public class AuthService(AppDbContext db, IConfiguration config)
{
    private readonly PasswordHasher<User> _hasher = new();

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(request.Password))
            throw new UnauthorizedAppException();

        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null) throw new UnauthorizedAppException();

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed) throw new UnauthorizedAppException();

        var hours = config.GetValue("Jwt:ExpiryHours", 8);
        var expires = DateTime.UtcNow.AddHours(hours);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(CurrentUserAccessor.TeamIdClaim, user.TeamId.ToString())
        };
        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"], audience: config["Jwt:Audience"],
            claims: claims, expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new LoginResponse(
            new JwtSecurityTokenHandler().WriteToken(token), expires,
            new UserDto(user.Id, user.Email, user.FullName, user.Role.ToString(), user.TeamId));
    }
}
