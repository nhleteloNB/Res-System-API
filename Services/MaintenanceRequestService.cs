using ResAPI.DTOs;
using ResAPI.Helpers;
using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using ResAPI.Services.Interfaces;

namespace ResAPI.Services
{
    public class MaintenanceRequestService : IMaintenanceRequestService
    {
        private readonly IMaintenanceRequestRepository _repo;
        private readonly IUnitRepository _unitRepo;
        private readonly IMaintenanceCategoryRepository _categoryRepo;
        private readonly IUserRepository _userRepo;

        public MaintenanceRequestService(
            IMaintenanceRequestRepository repo,
            IUnitRepository unitRepo,
            IMaintenanceCategoryRepository categoryRepo,
            IUserRepository userRepo)
        {
            _repo = repo;
            _unitRepo = unitRepo;
            _categoryRepo = categoryRepo;
            _userRepo = userRepo;
        }

        private static readonly Dictionary<MaintenanceStatus, MaintenanceStatus[]> AllowedTransitions = new()
        {
            [MaintenanceStatus.Pending] = new[]
            {
                MaintenanceStatus.Accepted,
                MaintenanceStatus.Cancelled
            },

            [MaintenanceStatus.Accepted] = new[]
            {
                MaintenanceStatus.InProgress,
                MaintenanceStatus.Cancelled
            },

            [MaintenanceStatus.InProgress] = new[]
            {
                MaintenanceStatus.Completed,
                MaintenanceStatus.Cancelled
            },

            [MaintenanceStatus.Completed] = Array.Empty<MaintenanceStatus>(),

            [MaintenanceStatus.Cancelled] = Array.Empty<MaintenanceStatus>()
        };

        public async Task<PagedResult<MaintenanceRequestDTO>> GetAllAsync(int page,int pageSize)
        {
            var requests = await _repo.GetAllRequestsAsync(page, pageSize);
            var totalCount = await _repo.GetTotalCountAsync();

            return new PagedResult<MaintenanceRequestDTO>
            {
                Data = requests.Select(ToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<MaintenanceRequestDTO?> GetByIdAsync(int id)
        {
            var request = await _repo.GetByIdRequestAsync(id);

            return request is null ? null : ToDto(request);
        }

        public async Task<MaintenanceRequestDTO> CreateAsync( CreateMaintenanceRequestDTO dto)
        {
            var unit = await _unitRepo.GetByIdUnitAsync(dto.UnitId);

            if (unit is null)
                throw new KeyNotFoundException($"Unit {dto.UnitId} not found.");

            var category = await _categoryRepo.GetByIdCategoryAsync(dto.CategoryId);

            if (category is null)
                throw new KeyNotFoundException($"Category {dto.CategoryId} not found.");

            var request = new MaintenanceRequest
            {
                UnitId = dto.UnitId,
                CategoryId = dto.CategoryId,
                ProblemDescription = dto.ProblemDescription,
                Status = MaintenanceStatus.Pending,
                CreatedAtUtc = DateTimeOffset.UtcNow
            };

            var created = await _repo.CreateAsync(request);

            created!.ReferenceNumber =
                $"MR-{DateTime.UtcNow:yyyy}-{created.Id:D5}";

            await _repo.UpdateAsync(created);

            var result = await _repo.GetByIdRequestAsync(created.Id);

            return ToDto(result!);
        }

        public async Task<MaintenanceRequestDTO?> UpdateAsync(int id, UpdateMaintenanceRequestDTO dto, int? currentUserId = null, UserRole? currentUserRole = null)
        {
            var request = await _repo.GetByIdRequestAsync(id);

            if (request is null)
                return null;

            if (currentUserRole == UserRole.Technician)
            {
                if (!currentUserId.HasValue)
                {
                    throw new UnauthorizedAccessException("Technician identity is required.");
                }

                if (request.AssignedTechnicianId != currentUserId.Value)
                {
                    throw new UnauthorizedAccessException("You can only update maintenance requests assigned to you.");
                }
            }

            if (dto.AssignedTechnicianId.HasValue)
            {
                var technician = await _userRepo.GetByIdUserAsync( dto.AssignedTechnicianId.Value);

                if (technician is not {IsActive: true})
                {
                    throw new InvalidOperationException("Inactive technicians cannot be assigned.");
                }

                if (technician is null)
                {
                    throw new KeyNotFoundException(
                        "Technician not found.");
                }

                if (technician.Role != UserRole.Technician)
                {
                    throw new InvalidOperationException(
                        "Assigned user must be a technician.");
                }

                if (!technician.IsAvailable)
                {
                    throw new InvalidOperationException(
                        $"{technician.FullName} is not available at the moment.");
                }

                request.AssignedTechnicianId = dto.AssignedTechnicianId;
                request.AssignedAtUtc = DateTimeOffset.UtcNow;
            }

            if (dto.Status.HasValue && dto.Status.Value != request.Status)
            {
                var newStatus = dto.Status.Value;

                if (!AllowedTransitions[request.Status]
                    .Contains(newStatus))
                {
                    throw new InvalidOperationException(
                        $"Cannot change status from {request.Status} to {newStatus}.");
                }

                request.Status = newStatus;

                if (newStatus == MaintenanceStatus.Completed)
                {
                    request.CompletedAtUtc = DateTimeOffset.UtcNow;
                }
            }

            if (!string.IsNullOrWhiteSpace(dto.CompletionNotes))
            {
                request.CompletionNotes = dto.CompletionNotes;
            }

            await _repo.UpdateAsync(request);

            var updated = await _repo.GetByIdRequestAsync(id);

            return ToDto(updated!);
        }

        public async Task<bool> ExistsAsync(int id) =>
            await _repo.ExistsAsync(id);

        public async Task<PagedResult<MaintenanceRequestDTO>> GetAllForUnitAsync(int unitId, int page, int pageSize)
        {
            var requests = await _repo.GetAllRequestsForUnitAsync(unitId, page,pageSize);
            var totalCount = await _repo.GetTotalCountForUnitAsync(unitId);

            return new PagedResult<MaintenanceRequestDTO>
            {
                Data = requests.Select(ToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<PagedResult<MaintenanceRequestDTO>> GetAssignedRequestsAsync(int technicianId, int page, int pageSize)
        {
            var requests = await _repo.GetAssignedRequestsAsync(technicianId, page, pageSize);

            var totalCount = await _repo.GetAssignedRequestsCountAsync(technicianId);

            return new PagedResult<MaintenanceRequestDTO>
            {
                Data = requests.Select(ToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private static MaintenanceRequestDTO ToDto( MaintenanceRequest m) => new MaintenanceRequestDTO
        {
            Id = m.Id,
            RoomNumber = m.Room?.UnitNumber ?? string.Empty,
            CategoryName = m.Category?.Name ?? string.Empty,
            ProblemDescription = m.ProblemDescription,
            Status = m.Status,
            TechnicianName = m.Technician?.FullName ?? string.Empty,
            ReferenceNumber = m.ReferenceNumber,
            CreatedAtUtc = m.CreatedAtUtc,
            AssignedAtUtc = m.AssignedAtUtc,
            CompletedAtUtc = m.CompletedAtUtc,
            CompletionNotes = m.CompletionNotes
        };
    }
}