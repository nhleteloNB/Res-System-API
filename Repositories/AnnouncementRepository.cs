using ResAPI.Data;
using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ResAPI.Repositories
{
    public class AnnouncementRepository : Repository<Announcement> ,IAnnouncementRepository
    {
        public AnnouncementRepository(AppDbContext db) : base(db) {}

        public async Task<IEnumerable<Announcement>> GetAllAnnouncementsAsync(AnnouncementCategory? category,int page,int pageSize)
        {
            var query = _db.Announcements.AsQueryable();

            if (category.HasValue)
                query = query.Where(a => a.Category == category.Value);

            return await query
                .Include(a => a.CreatedByStaff)
                .OrderByDescending(a => a.PublishFromUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalCountAsync(AnnouncementCategory? category)
        {
            var query = _db.Announcements.AsQueryable();

            if (category.HasValue)
                query = query.Where(a => a.Category == category.Value);

            return await query.CountAsync();
        }

        public async Task<Announcement?> GetByIdAnnouncementAsync(int id) =>
            await _db.Announcements
                .Include(a => a.CreatedByStaff)
                .FirstOrDefaultAsync(a => a.Id == id);
    }
}