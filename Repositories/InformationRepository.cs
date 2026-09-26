using ResAPI.Data;
using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ResAPI.Repositories
{
    public class InformationRepository : Repository<Information> ,IInformationRepository
    {
        public InformationRepository(AppDbContext db) : base(db) {}

        public async Task<IEnumerable<Information>> GetAllInformationsAsync(InformationSection? section, int page, int pageSize)
        {
            var query = _db.Informations.AsQueryable();

            if (section.HasValue)
                query = query.Where(i => i.Section == section.Value);

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalCountAsync(InformationSection? section)
        {
            var query = _db.Informations.AsQueryable();

            if (section.HasValue)
                query = query.Where(i => i.Section == section.Value);

            return await query.CountAsync();
        }

        public async Task<Information?> GetByIdInformationAsync(int id) =>
            await _db.Informations
                .FirstOrDefaultAsync(i => i.Id == id);
    }
}