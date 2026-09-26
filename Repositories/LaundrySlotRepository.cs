using ResAPI.Data;
using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ResAPI.Repositories
{
    public class LaundrySlotRepository : Repository<LaundrySlot> ,ILaundrySlotRepository
    {
        public LaundrySlotRepository(AppDbContext db) : base(db) {}

        public async Task<IEnumerable<LaundrySlot>> GetAllSlotsAsync(int page, int pagesize) =>
            await _db.LaundrySlots
                .Skip((page - 1) * pagesize)
                .Take(pagesize)
                .ToListAsync();

        public async Task<int> GetTotalCountAsync() =>
            await _db.LaundrySlots.CountAsync();

        public async Task<LaundrySlot?> GetByIdSlotAsync(int id) =>
            await _db.LaundrySlots
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<bool> IsSlotTakenAsync(int washerNumber, int? excludeId = null)
        {
            var query = _db.LaundrySlots.Where(c => c.WasherNumber == washerNumber);

            if(excludeId.HasValue)
                query = query.Where(c => c.Id != excludeId.Value);

            return await query.AnyAsync();
        }
    }
}