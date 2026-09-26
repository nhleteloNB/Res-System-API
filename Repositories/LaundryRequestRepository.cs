using ResAPI.Data;
using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ResAPI.Repositories
{
    public class LaundryRequestRepository : Repository<LaundryRequest> ,ILaundryRequestRepository
    {
        public LaundryRequestRepository(AppDbContext db) : base(db) {}

        public async Task<IEnumerable<LaundryRequest>> GetAllRequestsAsync(int page, int pagesize) =>
            await _db.LaundryRequests
                .Include(o => o.Unit)
                .Include(o => o.LaundrySlot)
                .Include(o => o.AssignedWasher)
                .Skip((page - 1) * pagesize)
                .Take(pagesize)
                .ToListAsync();

        public async Task<int> GetTotalCountAsync() =>
            await _db.LaundryRequests.CountAsync();

        public async Task<LaundryRequest?> GetByIdRequestAsync(int id) =>
            await _db.LaundryRequests
                .Include(o => o.Unit)
                .Include(o => o.LaundrySlot)
                .Include(o => o.AssignedWasher)
                .FirstOrDefaultAsync(l => l.Id == id);

        public async Task<IEnumerable<LaundryRequest>> GetAllRequestsForUnitAsync(int unitId, int page, int pageSize) =>
            await _db.LaundryRequests
                .Where(o => o.UnitId == unitId)
                .Include(o => o.Unit)
                .Include(o => o.LaundrySlot)
                .Include(o => o.AssignedWasher)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        public async Task<int> GetTotalCountForUnitAsync(int unitId) =>
            await _db.LaundryRequests.CountAsync(o => o.UnitId == unitId);

        public async Task<IEnumerable<LaundryRequest>> GetAssignedRequestsAsync(int washerId, int page, int pageSize)
        {
            return await _db.LaundryRequests
                .Include(m => m.Unit)
                .Include(m => m.LaundrySlot)
                .Include(m => m.AssignedWasher)
                .Where(m => m.AssignedWasherId == washerId)
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetAssignedRequestsCountAsync(int washerId)
        {
            return await _db.LaundryRequests
                .CountAsync(m => m.AssignedWasherId == washerId);
        }
    }
}