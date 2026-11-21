using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using ResAPI.DTOs;
using ResAPI.Services.Interfaces;
using ResAPI.Helpers;

namespace ResAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo) => _repo = repo;

        public async Task<PagedResult<UserDTO>> GetAllAsync(int page, int pageSize, string? currentRole)
        {
            var role = Enum.Parse<UserRole>(currentRole!);
            var users = await _repo.GetAllUsersAsync(page,pageSize,role);
            var totalCount = await _repo.GetTotalCountAsync();

            return new PagedResult<UserDTO>
            {
                Data = users.Select(ToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<UserDTO?> GetByIdAsync(int id)
        {
            var user = await _repo.GetByIdUserAsync(id);
            return user is null ? null : ToDto(user);
        }

        public async Task<UserDTO?> UpdateAsync(int id, UpdateUserDTO dto, UserRole currentUserRole)
        {
            var user = await _repo.GetByIdUserAsync(id);
            if (user is null) return null;

            if (currentUserRole == UserRole.Manager && user.Role == UserRole.Admin)
            {
                throw new UnauthorizedAccessException("You cannot modify administrators.");
            }

            if (dto.PhoneNumber is not null) user.PhoneNumber = dto.PhoneNumber;
            if (dto.IsActive is not null) user.IsActive = dto.IsActive.Value;

            await _repo.UpdateAsync(user);
            var updated = await _repo.GetByIdUserAsync(id);
            return ToDto(updated!);
        }

        public async Task<UserDTO?> SetAvailabilityAsync(int id, bool isAvailable)
        {
            var user = await _repo.GetByIdUserAsync(id);
            if (user is null) return null;

            user.IsAvailable = isAvailable;

            await _repo.UpdateAsync(user);
            var updated = await _repo.GetByIdUserAsync(id);
            return ToDto(updated!);
        }

        public async Task<bool> ExistsAsync(int id) =>
            await _repo.ExistsAsync(id);

        private static UserDTO ToDto(User u) => new UserDTO
        {
            Id = u.Id,
            Username = u.Username,
            FullName = u.FullName,
            PhoneNumber = u.PhoneNumber,
            Role = u.Role,
            Trade = u.Trade,
            IsActive = u.IsActive,
            IsAvailable = u.IsAvailable,
            CreatedAt = u.CreatedAt
        };
    }
}