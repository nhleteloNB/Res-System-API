using ResAPI.Data;
using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ResAPI.Repositories
{
    public class MaintenanceRequestRepository : Repository<MaintenanceRequest> ,IMaintenanceRequestRepository
    {
        public MaintenanceRequestRepository(AppDbContext db) : base(db) {}

        public async Task<IEnumerable<MaintenanceRequest>> GetAllRequestsAsync(int page, int pagesize) =>
            await _db.MaintenanceRequests
                .Include(o => o.Room)
                .Include(o => o.Category)
                .Include(o => o.Technician)
                .Skip((page - 1) * pagesize)
                .Take(pagesize)
                .ToListAsync();

        public async Task<int> GetTotalCountAsync() =>
            await _db.MaintenanceRequests.CountAsync();

        public async Task<MaintenanceRequest?> GetByIdRequestAsync(int id) =>
            await _db.MaintenanceRequests
                .Include(o => o.Room)
                .Include(o => o.Category)
                .Include(o => o.Technician)
                .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<IEnumerable<MaintenanceRequest>> GetAllRequestsForUnitAsync(int unitId, int page, int pageSize) =>
            await _db.MaintenanceRequests
                .Where(o => o.UnitId == unitId)
                .Include(o => o.Room)
                .Include(o => o.Category)
                .Include(o => o.Technician)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        public async Task<int> GetTotalCountForUnitAsync(int unitId) =>
            await _db.MaintenanceRequests.CountAsync(o => o.UnitId == unitId);

        public async Task<IEnumerable<MaintenanceRequest>> GetAssignedRequestsAsync(int technicianId, int page, int pageSize)
        {
            return await _db.MaintenanceRequests
                .Include(m => m.Room)
                .Include(m => m.Category)
                .Include(m => m.Technician)
                .Where(m => m.AssignedTechnicianId == technicianId)
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetAssignedRequestsCountAsync(int technicianId)
        {
            return await _db.MaintenanceRequests
                .CountAsync(m => m.AssignedTechnicianId == technicianId);
        }
    }
}