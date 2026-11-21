using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using ResAPI.DTOs;
using ResAPI.Services.Interfaces;
using ResAPI.Helpers;
using System.Security.Cryptography;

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
                Data = units.Select(u => ToDto(u)),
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
            var code = GenerateAccessCode();

            var unit = new Unit
            {
                UnitNumber = dto.UnitNumber,
                FloorLevel = dto.FloorLevel,
                AccessCode = code
            };

            var created = await _repo.CreateAsync(unit);
            return ToDto(created!, includeCode: true);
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

        public async Task<UnitDTO?> ResetAccessCodeAsync(int id)
        {
            var unit = await _repo.GetByIdUnitAsync(id);
            if (unit is null) return null;

            unit.AccessCode = GenerateAccessCode();

            await _repo.UpdateAsync(unit);
            return ToDto(unit, includeCode: true);
        }

        public async Task<UnitDTO?> GetAccessCodeAsync(int id)
        {
            var unit = await _repo.GetByIdUnitAsync(id);
            return unit is null ? null : ToDto(unit, includeCode: true);
        }

        private static string GenerateAccessCode() =>
            RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

        public async Task<bool> ExistsAsync(int id) =>
            await _repo.ExistsAsync(id);

        private static UnitDTO ToDto(Unit c, bool includeCode = false) => new UnitDTO
        {
            Id = c.Id,
            UnitNumber = c.UnitNumber,
            FloorLevel = c.FloorLevel,
            HasAccessCode = c.AccessCode is not null,
            AccessCode = includeCode ? c.AccessCode : null
        };
    }
}