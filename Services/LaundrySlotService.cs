using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using ResAPI.DTOs;
using ResAPI.Services.Interfaces;
using ResAPI.Helpers;

namespace ResAPI.Services
{
    public class LaundrySlotService : ILaundrySlotService
    {
        private readonly ILaundrySlotRepository _repo;
        public LaundrySlotService(ILaundrySlotRepository repo) => _repo = repo;

        public async Task<PagedResult<LaundrySlotDTO>> GetAllAsync(int page, int pageSize)
        {
            var slots = await _repo.GetAllSlotsAsync(page, pageSize);
            var totalCount = await _repo.GetTotalCountAsync();

            return new PagedResult<LaundrySlotDTO>
            {
                Data = slots.Select(ToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<LaundrySlotDTO?> GetByIdAsync(int id)
        {
            var slot = await _repo.GetByIdSlotAsync(id);
            return slot is null ? null : ToDto(slot);
        }

        public async Task<LaundrySlotDTO> CreateAsync(CreateLaundrySlotDTO dto)
        {
            var slot = new LaundrySlot
            {
                WasherNumber = dto.WasherNumber,
                IsAvailable = dto.IsAvailable
            };

            var created = await _repo.CreateAsync(slot);
            return ToDto(created!);
        }

        public async Task<LaundrySlotDTO?> UpdateAsync(int id, UpdateLaundrySlotDTO dto)
        {
            var slot = await _repo.GetByIdSlotAsync(id);
            if (slot is null) return null;

            slot.WasherNumber = dto.WasherNumber ?? slot.WasherNumber;
            slot.IsAvailable = dto.IsAvailable ?? slot.IsAvailable;

            await _repo.UpdateAsync(slot);
            var updated = await _repo.GetByIdSlotAsync(id);
            return ToDto(updated!);
        }

        public async Task<bool> ExistsAsync(int id) =>
            await _repo.ExistsAsync(id);

        private static LaundrySlotDTO ToDto(LaundrySlot s) => new LaundrySlotDTO
        {
            Id = s.Id,
            WasherNumber = s.WasherNumber,
            IsAvailable = s.IsAvailable
        };
    }
}