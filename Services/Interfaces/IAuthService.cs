using ResAPI.DTOs.Auth;
using ResAPI.Models;

namespace ResAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto, UserRole currentUserRole);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }
}