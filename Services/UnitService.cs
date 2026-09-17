using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using ResAPI.DTOs;
using ResAPI.Services.Interfaces;
using ResAPI.Helpers;

namespace ResAPI.Services
{
    public class UnitService : IUnitService
    {
        private readonly IUnitRepository _repo;
        public UnitService(IUnitRepository repo) => _repo = repo;

        public async Task<PagedResult<UnitDTO>> GetAllAsync(int page, int pageSize)
        {
            var units = await _repo.GetAllUnitsAsync(page, pageSize);
            var totalCount = await _repo.GetTotalCountAsync();

            return new PagedResult<UnitDTO>
            {
                Data = units.Select(ToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<UnitDTO?> GetByIdAsync(int id)
        {
            var unit = await _repo.GetByIdUnitAsync(id);
            return unit is null ? null : ToDto(unit);
        }

        public async Task<UnitDTO> CreateAsync(CreateUnitDTO dto)
        {
            var unit = new Unit
            {
                UnitNumber = dto.UnitNumber,
                FloorLevel = dto.FloorLevel
            };

            var created = await _repo.CreateAsync(unit);
            return ToDto(created!);
        }

        public async Task<UnitDTO?> UpdateAsync(int id, UpdateUnitDTO dto)
        {
            var unit = await _repo.GetByIdUnitAsync(id);
            if (unit is null) return null;

            if (dto.UnitNumber is not null) unit.UnitNumber = dto.UnitNumber;
            if (dto.FloorLevel is not null) unit.FloorLevel = dto.FloorLevel;

            await _repo.UpdateAsync(unit);
            var updated = await _repo.GetByIdUnitAsync(id);
            return ToDto(updated!);
        }

        public async Task<bool> ExistsAsync(int id) =>
            await _repo.ExistsAsync(id);

        private static UnitDTO ToDto(Unit c) => new UnitDTO
        {
            Id = c.Id,
            UnitNumber = c.UnitNumber,
            FloorLevel = c.FloorLevel
        };
    }
}