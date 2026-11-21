using ResAPI.DTOs;
using ResAPI.Repositories.Interfaces;
using ResAPI.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace ResAPI.Services
{
    public class TrackingService : ITrackingService
    {
        private const int MaxPerType = 30;

        private readonly IUnitRepository _unitRepo;
        private readonly IMaintenanceRequestRepository _maintenanceRepo;
        private readonly ILaundryRequestRepository _laundryRepo;

        public TrackingService(
            IUnitRepository unitRepo,
            IMaintenanceRequestRepository maintenanceRepo,
            ILaundryRequestRepository laundryRepo)
        {
            _unitRepo = unitRepo;
            _maintenanceRepo = maintenanceRepo;
            _laundryRepo = laundryRepo;
        }
        
        private static bool CodesMatch(string stored, string supplied) =>
            CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(stored),
                Encoding.UTF8.GetBytes(supplied));

        public async Task<TrackingResultDTO?> TrackAsync(int unitId, string accessCode)
        {
            var unit = await _unitRepo.GetByIdUnitAsync(unitId);

            if (unit is null || unit.AccessCode is null || !CodesMatch(unit.AccessCode, accessCode.Trim()))
                return null;

            var maintenanceCount = await _maintenanceRepo.GetTotalCountForUnitAsync(unitId);
            var laundryCount = await _laundryRepo.GetTotalCountForUnitAsync(unitId);

            var maintenance = maintenanceCount == 0
                ? Enumerable.Empty<Models.MaintenanceRequest>()
                : await _maintenanceRepo.GetAllRequestsForUnitAsync(unitId, 1, maintenanceCount);

            var laundry = laundryCount == 0
                ? Enumerable.Empty<Models.LaundryRequest>()
                : await _laundryRepo.GetAllRequestsForUnitAsync(unitId, 1, laundryCount);

            return new TrackingResultDTO
            {
                UnitId = unit.Id,
                UnitNumber = unit.UnitNumber,
                FloorLevel = unit.FloorLevel,
                Maintenance = maintenance
                    .OrderByDescending(m => m.CreatedAtUtc)
                    .Take(MaxPerType)
                    .Select(m => new TrackedMaintenanceDTO
                    {
                        Id = m.Id,
                        ReferenceNumber = m.ReferenceNumber,
                        CategoryName = m.Category?.Name ?? string.Empty,
                        ProblemDescription = m.ProblemDescription,
                        Status = m.Status,
                        CreatedAtUtc = m.CreatedAtUtc,
                        AssignedAtUtc = m.AssignedAtUtc,
                        CompletedAtUtc = m.CompletedAtUtc,
                        CompletionNotes = m.CompletionNotes
                    })
                    .ToList(),
                Laundry = laundry
                    .OrderByDescending(l => l.CreatedAtUtc)
                    .Take(MaxPerType)
                    .Select(l => new TrackedLaundryDTO
                    {
                        Id = l.Id,
                        ReferenceNumber = l.ReferenceNumber,
                        Status = l.Status,
                        WasherNumber = l.LaundrySlot?.WasherNumber ?? 0,
                        CreatedAtUtc = l.CreatedAtUtc,
                        AssignedAtUtc = l.AssignedAtUtc,
                        DroppedOffAtUtc = l.DroppedOffAtUtc,
                        WashingStartedAtUtc = l.WashingStartedAtUtc,
                        ReadyAtUtc = l.ReadyAtUtc,
                        CollectedAtUtc = l.CollectedAtUtc
                    })
                    .ToList()
            };
        }
    }
}