using System.ComponentModel.DataAnnotations;
using ResAPI.Models;

namespace ResAPI.DTOs
{
    public class TrackRequestDTO
    {
        [Required]
        public int UnitId { get; set; }

        [Required]
        public string AccessCode { get; set; } = "";
    }

    public class TrackedMaintenanceDTO
    {
        public int Id { get; set; }
        public string ReferenceNumber { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public string ProblemDescription { get; set; } = "";
        public MaintenanceStatus Status { get; set; }
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset? AssignedAtUtc { get; set; }
        public DateTimeOffset? CompletedAtUtc { get; set; }
        public string? CompletionNotes { get; set; }
    }

    public class TrackedLaundryDTO
    {
        public int Id { get; set; }
        public string ReferenceNumber { get; set; } = "";
        public LaundryStatus Status { get; set; }
        public int WasherNumber { get; set; }
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset? AssignedAtUtc { get; set; }
        public DateTimeOffset? DroppedOffAtUtc { get; set; }
        public DateTimeOffset? WashingStartedAtUtc { get; set; }
        public DateTimeOffset? ReadyAtUtc { get; set; }
        public DateTimeOffset? CollectedAtUtc { get; set; }
    }

    public class TrackingResultDTO
    {
        public int UnitId { get; set; }
        public string UnitNumber { get; set; } = "";
        public string FloorLevel { get; set; } = "";
        public List<TrackedMaintenanceDTO> Maintenance { get; set; } = new();
        public List<TrackedLaundryDTO> Laundry { get; set; } = new();
    }
}
