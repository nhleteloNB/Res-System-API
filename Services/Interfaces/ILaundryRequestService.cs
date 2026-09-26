using ResAPI.DTOs;
using ResAPI.Helpers;
using ResAPI.Models;

namespace ResAPI.Services.Interfaces
{
    public interface ILaundryRequestService
    {
        Task<PagedResult<LaundryRequestDTO>> GetAllAsync(int page, int pageSize);
        Task<LaundryRequestDTO?> GetByIdAsync(int id);
        Task<LaundryRequestDTO> CreateAsync(CreateLaundryRequestDTO dto);
        Task<LaundryRequestDTO?> UpdateAsync(int id, UpdateLaundryRequestDTO dto, int? currentUserId = null, UserRole? currentUserRole = null);
        Task<bool> ExistsAsync(int id);
        Task<PagedResult<LaundryRequestDTO>> GetAllForUnitAsync(int unitId, int page, int pageSize);
        Task<PagedResult<LaundryRequestDTO>> GetAssignedRequestsAsync(int washerId, int page, int pageSize);
    }
}