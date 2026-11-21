using ResAPI.DTOs;
using ResAPI.Helpers;
using ResAPI.Models;

namespace ResAPI.Services.Interfaces
{
    public interface IAnnouncementService
    {
        Task<PagedResult<AnnouncementDTO>> GetAllAsync(AnnouncementCategory? category, int page, int pageSize);
        Task<AnnouncementDTO?> GetByIdAsync(int id);
        Task<AnnouncementDTO> CreateAsync(CreateAnnouncementDTO dto);
        Task<AnnouncementDTO?> UpdateAsync(int id, UpdateAnnouncementDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}