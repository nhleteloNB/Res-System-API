using ResAPI.Models;

namespace ResAPI.Repositories.Interfaces
{
    public interface IMaintenanceCategoryRepository : IRepository<MaintenanceCategory>
    {
        Task<IEnumerable<MaintenanceCategory>> GetAllCategoriesAsync(int page, int pageSize);
        Task<int> GetTotalCountAsync();
        Task<MaintenanceCategory?> GetByIdCategoryAsync(int id);
        Task<bool> IsNameTakenAsync(string userName, int? excludedId = null);
    }
}