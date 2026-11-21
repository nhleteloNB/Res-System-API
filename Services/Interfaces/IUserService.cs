using ResAPI.DTOs;
using ResAPI.Helpers;
using ResAPI.Models;

namespace ResAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<PagedResult<UserDTO>> GetAllAsync(int page, int pageSize, string? currentRole);
        Task<UserDTO?> GetByIdAsync(int id);
        Task<UserDTO?> UpdateAsync(int id , UpdateUserDTO dto, UserRole currentUserRole);
        Task<UserDTO?> SetAvailabilityAsync(int id, bool isAvailable);
        Task<bool> ExistsAsync(int id);
    }
}