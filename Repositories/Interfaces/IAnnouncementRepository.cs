using ResAPI.Models;

namespace ResAPI.Repositories.Interfaces
{
    public interface IAnnouncementRepository : IRepository<Announcement>
    {
        Task<IEnumerable<Announcement>> GetAllAnnouncementsAsync(AnnouncementCategory? category, int page, int pageSize);
        Task<int> GetTotalCountAsync(AnnouncementCategory? category);
        Task<Announcement?> GetByIdAnnouncementAsync(int id);
    }
}