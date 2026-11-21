using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using ResAPI.DTOs;
using ResAPI.Services.Interfaces;
using ResAPI.Helpers;

namespace ResAPI.Services
{
    public class InformationService : IInformationService
    {
        private readonly IInformationRepository _repo;
        public InformationService(IInformationRepository repo) => _repo = repo;

        public async Task<PagedResult<InformationDTO>> GetAllAsync(InformationSection? section, int page, int pageSize)
        {
            var informations = await _repo.GetAllInformationsAsync(section, page, pageSize);
            var totalCount = await _repo.GetTotalCountAsync(section);

            return new PagedResult<InformationDTO>
            {
                Data = informations.Select(ToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<InformationDTO?> GetByIdAsync(int id)
        {
            var information = await _repo.GetByIdInformationAsync(id);
            return information is null ? null : ToDto(information);
        }

        public async Task<InformationDTO> CreateAsync(CreateInformationDTO dto)
        {
            var information = new Information
            {
                Section = dto.Section,
                Title = dto.Title,
                Content = dto.Content
            };

            var created = await _repo.CreateAsync(information);
            return ToDto(created!);
        }

        public async Task<InformationDTO?> UpdateAsync(int id, UpdateInformationDTO dto)
        {
            var information = await _repo.GetByIdInformationAsync(id);
            if (information is null) return null;

            if (dto.Section is not null) information.Section = dto.Section.Value;
            if (dto.Title is not null) information.Title = dto.Title;
            if (dto.Content is not null) information.Content = dto.Content;

            await _repo.UpdateAsync(information);
            var updated = await _repo.GetByIdInformationAsync(id);
            return ToDto(updated!);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var information = await _repo.GetByIdInformationAsync(id);
            if (information is null) return false;

            await _repo.DeleteAsync(information);
            return true;
        }

        public async Task<bool> ExistsAsync(int id) =>
            await _repo.ExistsAsync(id);

        private static InformationDTO ToDto(Information i) => new InformationDTO
        {
            Id = i.Id,
            Section = i.Section,
            Title = i.Title,
            Content = i.Content
        };
    }
}