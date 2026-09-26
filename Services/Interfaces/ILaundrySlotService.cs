using ResAPI.DTOs;
using ResAPI.Helpers;

namespace ResAPI.Services.Interfaces
{
    public interface ILaundrySlotService
    {
        Task<PagedResult<LaundrySlotDTO>> GetAllAsync(int page, int pageSize);
        Task<LaundrySlotDTO?> GetByIdAsync(int id);
        Task<LaundrySlotDTO> CreateAsync(CreateLaundrySlotDTO dto);
        Task<LaundrySlotDTO?> UpdateAsync(int id, UpdateLaundrySlotDTO dto);
        Task<bool> ExistsAsync(int id);
    }
}