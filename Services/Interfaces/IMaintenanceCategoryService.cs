using ResAPI.DTOs;
using ResAPI.Helpers;

namespace ResAPI.Services.Interfaces
{
    public interface IMaintenanceCategoryService
    {
        Task<PagedResult<MaintenanceCategoryDTO>> GetAllAsync(int page, int pageSize);
        Task<MaintenanceCategoryDTO?> GetByIdAsync(int id);
        Task<MaintenanceCategoryDTO> CreateAsync(CreateMaintenanceCategoryDTO dto);
        Task<MaintenanceCategoryDTO?> UpdateAsync(int id, UpdateMaintenanceCategoryDTO dto);
        Task<bool> ExistsAsync(int id);
    }
}