using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ResAPI.Data;
using ResAPI.DTOs.Auth;
using ResAPI.Models;
using ResAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ResAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, UserRole currentUserRole)
        {

            if (currentUserRole == UserRole.Manager && (dto.Role == UserRole.Admin ||dto.Role == UserRole.Manager))
            {
                throw new UnauthorizedAccessException(
                    "Managers can only create staff users.");
            }

            if(await _db.Users.AnyAsync(u =>
                u.Username == dto.Username ||
                u.PhoneNumber == dto.PhoneNumber))
            {
                throw new InvalidOperationException(
                "Username or phone number already registered.");
            };

            if (dto.Role == UserRole.Technician && dto.Trade == null)
            {
                throw new InvalidOperationException(
                "Technician users must have a trade.");
            }
            
            if (dto.Role != UserRole.Technician)
            {
                dto.Trade = null;
            }

            var user = new User
            {
                Username = dto.Username,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                Role = dto.Role,
                Trade = dto.Trade,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return GenerateToken(user);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == dto.Username && u.IsActive)
                    ?? throw new UnauthorizedAccessException("Invalid credentials.");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid credentials.");

            return GenerateToken(user);
        }

        private AuthResponseDto GenerateToken(User user)
        {
            var jwtSettings = _config.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddHours(double.Parse(jwtSettings["ExpiresInHours"]!));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(JwtRegisteredClaimNames.PhoneNumber, user.PhoneNumber),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("userId", user.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Username = user.Username,
                Role = user.Role.ToString(),
                UserId = user.Id,
                ExpiresAt = expires
            };
        }
    }
}