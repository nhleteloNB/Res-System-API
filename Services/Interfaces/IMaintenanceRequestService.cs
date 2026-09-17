using ResAPI.DTOs;
using ResAPI.Helpers;
using ResAPI.Models;

namespace ResAPI.Services.Interfaces
{
    public interface IMaintenanceRequestService
    {
        Task<PagedResult<MaintenanceRequestDTO>> GetAllAsync(int page, int pageSize);
        Task<MaintenanceRequestDTO?> GetByIdAsync(int id);
        Task<MaintenanceRequestDTO> CreateAsync(CreateMaintenanceRequestDTO dto);
        Task<MaintenanceRequestDTO?> UpdateAsync(int id, UpdateMaintenanceRequestDTO dto, int? currentUserId = null, UserRole? currentUserRole = null);
        Task<bool> ExistsAsync(int id);
        Task<PagedResult<MaintenanceRequestDTO>> GetAllForUnitAsync(int unitId, int page, int pageSize);
        Task<PagedResult<MaintenanceRequestDTO>> GetAssignedRequestsAsync(int technicianId, int page, int pageSize);
    }
}