using ResAPI.DTOs;
using ResAPI.Helpers;
using ResAPI.Models;

namespace ResAPI.Services.Interfaces
{
    public interface IInformationService
    {
        Task<PagedResult<InformationDTO>> GetAllAsync(InformationSection? section, int page, int pageSize);
        Task<InformationDTO?> GetByIdAsync(int id);
        Task<InformationDTO> CreateAsync(CreateInformationDTO dto);
        Task<InformationDTO?> UpdateAsync(int id, UpdateInformationDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}