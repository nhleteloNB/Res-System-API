using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using ResAPI.DTOs;
using ResAPI.Services.Interfaces;
using ResAPI.Helpers;

namespace ResAPI.Services
{
    public class MaintenanceCategoryService : IMaintenanceCategoryService
    {
        private readonly IMaintenanceCategoryRepository _repo;
        public MaintenanceCategoryService(IMaintenanceCategoryRepository repo) => _repo = repo;

        public async Task<PagedResult<MaintenanceCategoryDTO>> GetAllAsync(int page, int pageSize)
        {
            var categories = await _repo.GetAllCategoriesAsync(page, pageSize);
            var totalCount = await _repo.GetTotalCountAsync();

            return new PagedResult<MaintenanceCategoryDTO>
            {
                Data = categories.Select(ToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<MaintenanceCategoryDTO?> GetByIdAsync(int id)
        {
            var category = await _repo.GetByIdCategoryAsync(id);
            return category is null ? null : ToDto(category);
        }

        public async Task<MaintenanceCategoryDTO> CreateAsync(CreateMaintenanceCategoryDTO dto)
        {
            var category = new MaintenanceCategory
            {
                Name = dto.Name
            };

            var created = await _repo.CreateAsync(category);
            return ToDto(created!);
        }

        public async Task<MaintenanceCategoryDTO?> UpdateAsync(int id, UpdateMaintenanceCategoryDTO dto)
        {
            var category = await _repo.GetByIdCategoryAsync(id);
            if (category is null) return null;

            if (dto.Name is not null) category.Name = dto.Name;

            await _repo.UpdateAsync(category);
            var updated = await _repo.GetByIdCategoryAsync(id);
            return ToDto(updated!);
        }

        public async Task<bool> ExistsAsync(int id) =>
            await _repo.ExistsAsync(id);

        private static MaintenanceCategoryDTO ToDto(MaintenanceCategory c) => new MaintenanceCategoryDTO
        {
            Id = c.Id,
            Name = c.Name,
        };
    }
}