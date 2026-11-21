using ResAPI.DTOs;
using ResAPI.Helpers;

namespace ResAPI.Services.Interfaces
{
    public interface IUnitService
    {
        Task<PagedResult<UnitDTO>> GetAllAsync(int page, int pageSize);
        Task<UnitDTO?> GetByIdAsync(int id);
        Task<UnitDTO> CreateAsync(CreateUnitDTO dto);
        Task<UnitDTO?> UpdateAsync(int id, UpdateUnitDTO dto);
        Task<UnitDTO?> GetAccessCodeAsync(int id);
        Task<UnitDTO?> ResetAccessCodeAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}