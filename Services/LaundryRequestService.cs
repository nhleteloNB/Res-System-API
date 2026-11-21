using ResAPI.DTOs;
using ResAPI.Helpers;
using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using ResAPI.Services.Interfaces;

namespace ResAPI.Services
{
    public class LaundryRequestService : ILaundryRequestService
    {
        private readonly ILaundryRequestRepository _repo;
        private readonly IUnitRepository _unitRepo;
        private readonly ILaundrySlotRepository _slotRepo;
        private readonly IUserRepository _userRepo;

        public LaundryRequestService(
            ILaundryRequestRepository repo,
            IUnitRepository unitRepo,
            ILaundrySlotRepository slotRepo,
            IUserRepository userRepo)
        {
            _repo = repo;
            _unitRepo = unitRepo;
            _slotRepo = slotRepo;
            _userRepo = userRepo;
        }

        private static readonly Dictionary<LaundryStatus, LaundryStatus[]> AllowedTransitions = new()
        {
            [LaundryStatus.Received] = new[]
            {
                LaundryStatus.Accepted,
                LaundryStatus.Declined
            },

            [LaundryStatus.Accepted] = new[]
            {
                LaundryStatus.DroppedOff,
                LaundryStatus.Cancelled
            },

            [LaundryStatus.DroppedOff] = new[]
            {
                LaundryStatus.InProgress,
                LaundryStatus.Cancelled
            },

            [LaundryStatus.InProgress] = new[]
            {
                LaundryStatus.Completed,
                LaundryStatus.Cancelled
            },

            [LaundryStatus.Completed] = new[]
            {
                LaundryStatus.Collected
            },

            [LaundryStatus.Collected] = Array.Empty<LaundryStatus>(),
            [LaundryStatus.Declined] = Array.Empty<LaundryStatus>(),
            [LaundryStatus.Cancelled] = Array.Empty<LaundryStatus>()
        };

        public async Task<PagedResult<LaundryRequestDTO>> GetAllAsync(int page,int pageSize)
        {
            var requests = await _repo.GetAllRequestsAsync(page, pageSize);
            var totalCount = await _repo.GetTotalCountAsync();

            return new PagedResult<LaundryRequestDTO>
            {
                Data = requests.Select(ToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<LaundryRequestDTO?> GetByIdAsync(int id)
        {
            var request = await _repo.GetByIdRequestAsync(id);

            return request is null ? null : ToDto(request);
        }

        public async Task<LaundryRequestDTO> CreateAsync( CreateLaundryRequestDTO dto)
        {
            var unit = await _unitRepo.GetByIdUnitAsync(dto.UnitId);

            if (unit is null)
                throw new KeyNotFoundException($"Unit {dto.UnitId} not found.");

            var request = new LaundryRequest
            {
                UnitId = dto.UnitId,
                Status = LaundryStatus.Received,
                CreatedAtUtc = DateTimeOffset.UtcNow
            };

            var created = await _repo.CreateAsync(request);

            created!.ReferenceNumber =
                $"LR-{DateTime.UtcNow:yyyy}-{created.Id:D5}";

            await _repo.UpdateAsync(created);

            var result = await _repo.GetByIdRequestAsync(created.Id);

            return ToDto(result!);
        }

        public async Task<LaundryRequestDTO?> UpdateAsync(int id, UpdateLaundryRequestDTO dto, int? currentUserId = null, UserRole? currentUserRole = null)
        {
            var request = await _repo.GetByIdRequestAsync(id);

            if (request is null)
                return null;

            if (currentUserRole == UserRole.Washer)
            {
                if (!currentUserId.HasValue)
                {
                    throw new UnauthorizedAccessException("Washer identity is required.");
                }

                if (request.AssignedWasherId != currentUserId.Value)
                {
                    throw new UnauthorizedAccessException("You can only update laundry requests assigned to you.");
                }
            }

            if (dto.AssignedWasherId.HasValue)
            {
                var washer = await _userRepo.GetByIdUserAsync(dto.AssignedWasherId.Value);

                if (washer is null)
                {
                    throw new KeyNotFoundException(
                        "Washer not found.");
                }

                if (washer is not {IsActive: true})
                {
                    throw new InvalidOperationException("Inactive washers cannot be assigned.");
                }

                if (washer.Role != UserRole.Washer)
                {
                    throw new InvalidOperationException(
                        "Assigned user must be a washer.");
                }

                if (!washer.IsAvailable)
                {
                    throw new InvalidOperationException(
                        $"{washer.FullName} is not available at the moment.");
                }

                request.AssignedWasherId = dto.AssignedWasherId;
            }

            if (dto.SlotId.HasValue)
            {
                var slot = await _slotRepo.GetByIdSlotAsync(dto.SlotId.Value);

                if (slot is null)
                {
                    throw new KeyNotFoundException(
                        "Laundry slot not found.");
                }

                if (!slot.IsAvailable)
                {
                    throw new InvalidOperationException(
                        $"Washer {slot.WasherNumber} is not available at the moment.");
                }

                request.SlotId = dto.SlotId;

                slot.IsAvailable = false;

                await _slotRepo.UpdateAsync(slot);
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

                if (newStatus == LaundryStatus.Accepted)
                {
                    if (request.AssignedWasherId is null)
                    {
                        throw new InvalidOperationException(
                        "A washer must be assigned before accepting the request.");
                    }
                
                    if (request.SlotId is null)
                    {
                        throw new InvalidOperationException(
                        "A laundry slot must be assigned before accepting the request.");
                    }

                    request.AssignedAtUtc = DateTimeOffset.UtcNow;
                }

                request.Status = newStatus;

                if (newStatus == LaundryStatus.DroppedOff)
                {
                    request.DroppedOffAtUtc = DateTimeOffset.UtcNow;
                }

                else if (newStatus == LaundryStatus.InProgress)
                {
                    request.SlotId = dto.SlotId ?? request.SlotId;
                    request.WashingStartedAtUtc = DateTimeOffset.UtcNow;
                }

                else if (newStatus == LaundryStatus.Completed)
                {
                    request.ReadyAtUtc = DateTimeOffset.UtcNow;
                }
                else if (newStatus == LaundryStatus.Collected)
                {
                    request.CollectedAtUtc = DateTimeOffset.UtcNow;
                }
            }

            await _repo.UpdateAsync(request);

            var updated = await _repo.GetByIdRequestAsync(id);

            return ToDto(updated!);
        }

        public async Task<bool> ExistsAsync(int id) =>
            await _repo.ExistsAsync(id);

        public async Task<PagedResult<LaundryRequestDTO>> GetAllForUnitAsync(int unitId, int page, int pageSize)
        {
            var requests = await _repo.GetAllRequestsForUnitAsync(unitId, page,pageSize);
            var totalCount = await _repo.GetTotalCountForUnitAsync(unitId);

            return new PagedResult<LaundryRequestDTO>
            {
                Data = requests.Select(ToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<PagedResult<LaundryRequestDTO>> GetAssignedRequestsAsync(int washerId, int page, int pageSize)
        {
            var requests = await _repo.GetAssignedRequestsAsync(washerId, page, pageSize);

            var totalCount = await _repo.GetAssignedRequestsCountAsync(washerId);

            return new PagedResult<LaundryRequestDTO>
            {
                Data = requests.Select(ToDto),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private static LaundryRequestDTO ToDto( LaundryRequest l) => new LaundryRequestDTO
        {
            Id = l.Id,
            RoomNumber = l.Unit?.UnitNumber ?? string.Empty,
            FloorLevel = l.Unit?.FloorLevel ?? string.Empty,
            WasherNumber = l.LaundrySlot?.WasherNumber ?? 0,
            Status = l.Status,
            AssignedWasher = l.AssignedWasher?.FullName ?? string.Empty,
            ReferenceNumber = l.ReferenceNumber,
            CreatedAtUtc = l.CreatedAtUtc,
            AssignedAtUtc = l.AssignedAtUtc,
            DroppedOffAtUtc = l.DroppedOffAtUtc,
            WashingStartedAtUtc = l.WashingStartedAtUtc,
            ReadyAtUtc = l.ReadyAtUtc,
            CollectedAtUtc = l.CollectedAtUtc
        };
    }
}