using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using ResAPI.DTOs;
using ResAPI.Services.Interfaces;
using ResAPI.Helpers;

namespace ResAPI.Services
{
    public class AnnouncementService : IAnnouncementService
    {
        private readonly IAnnouncementRepository _repo;
        public AnnouncementService(IAnnouncementRepository repo) => _repo = repo;

        public async Task<PagedResult<AnnouncementDTO>> GetAllAsync(AnnouncementCategory? category, int page, int pageSize)
        {
            var announcements = await _repo.GetAllAnnouncementsAsync(category, page, pageSize);
            var totalCount = await _repo.GetTotalCountAsync(category);

            return new PagedResult<AnnouncementDTO>
            {
                Data = announcements.Select(ToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<AnnouncementDTO?> GetByIdAsync(int id)
        {
            var announcement = await _repo.GetByIdAnnouncementAsync(id);
            return announcement is null ? null : ToDto(announcement);
        }

        public async Task<AnnouncementDTO> CreateAsync(CreateAnnouncementDTO dto)
        {
            var announcement = new Announcement
            {
                Category = dto.Category,
                Title = dto.Title,
                Body = dto.Body,
                IsPublished = dto.IsPublished,
                PublishFromUtc = DateTimeOffset.UtcNow,
                CreatedByStaffId = dto.CreatedByStaffId
            };

            var created = await _repo.CreateAsync(announcement);
            var result = await _repo.GetByIdAnnouncementAsync(created!.Id);
            return ToDto(result!);
        }

        public async Task<AnnouncementDTO?> UpdateAsync(int id, UpdateAnnouncementDTO dto)
        {
            var announcement = await _repo.GetByIdAnnouncementAsync(id);
            if (announcement is null) return null;

            if (dto.Category is not null) announcement.Category = dto.Category.Value;
            if (dto.Title is not null) announcement.Title = dto.Title;
            if (dto.Body is not null) announcement.Body = dto.Body;
            if (dto.IsPublished.HasValue)announcement.IsPublished = dto.IsPublished.Value;

            await _repo.UpdateAsync(announcement);
            var updated = await _repo.GetByIdAnnouncementAsync(id);
            return ToDto(updated!);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var announcement = await _repo.GetByIdAnnouncementAsync(id);
            if (announcement is null) return false;

            await _repo.DeleteAsync(announcement);
            return true;
        }

        public async Task<bool> ExistsAsync(int id) =>
            await _repo.ExistsAsync(id);

        private static AnnouncementDTO ToDto(Announcement i) => new AnnouncementDTO
        {
            Id = i.Id,
            Category = i.Category,
            Title = i.Title,
            Body = i.Body,
            PublishFromUtc = i.PublishFromUtc,
            IsPublished = i.IsPublished,
            CreatedBy = i.CreatedByStaff?.FullName ?? string.Empty,
        };
    }
}