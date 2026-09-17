using ResAPI.Data;
using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ResAPI.Repositories
{
    public class UnitRepository : Repository<Unit> ,IUnitRepository
    {
        public UnitRepository(AppDbContext db) : base(db) {}

        public async Task<IEnumerable<Unit>> GetAllUnitsAsync(int page, int pagesize) =>
            await _db.Units
                .Skip((page - 1) * pagesize)
                .Take(pagesize)
                .ToListAsync();

        public async Task<int> GetTotalCountAsync() =>
            await _db.Units.CountAsync();

        public async Task<Unit?> GetByIdUnitAsync(int id) =>
            await _db.Units
                .FirstOrDefaultAsync(c => c.Id == id);
            
        public async Task<bool> IsUnitTakenAsync(string name, int? excludeId = null)
        {
            var query = _db.Units.Where(c => c.UnitNumber == name);

            if(excludeId.HasValue)
                query = query.Where(c => c.Id != excludeId.Value);

            return await query.AnyAsync();
        }
    }
}