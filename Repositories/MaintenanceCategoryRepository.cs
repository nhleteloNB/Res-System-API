using ResAPI.Data;
using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ResAPI.Repositories
{
    public class MaintenanceCategoryRepository : Repository<MaintenanceCategory> ,IMaintenanceCategoryRepository
    {
        public MaintenanceCategoryRepository(AppDbContext db) : base(db) {}

        public async Task<IEnumerable<MaintenanceCategory>> GetAllCategoriesAsync(int page, int pagesize) =>
            await _db.Categories
                .Skip((page - 1) * pagesize)
                .Take(pagesize)
                .ToListAsync();

        public async Task<int> GetTotalCountAsync() =>
            await _db.Categories.CountAsync();

        public async Task<MaintenanceCategory?> GetByIdCategoryAsync(int id) =>
            await _db.Categories
                .FirstOrDefaultAsync(c => c.Id == id);
            
        public async Task<bool> IsNameTakenAsync(string name, int? excludeId = null)
        {
            var query = _db.Categories.Where(c => c.Name == name);

            if(excludeId.HasValue)
                query = query.Where(c => c.Id != excludeId.Value);

            return await query.AnyAsync();
        }
    }
}