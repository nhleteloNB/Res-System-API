using System.ComponentModel.DataAnnotations;

namespace ResAPI.Models
{
    public enum MaintenanceStatus
    {
        Pending,
        Accepted,
        InProgress,
        Completed,
        Cancelled
    }
    public class MaintenanceRequest
    {
        public int Id {get; set;}

        [Required]
        public int UnitId { get; set; }
        public Unit Room {get; set;} = null!;

        [Required]
        public int CategoryId { get; set; }
        public MaintenanceCategory Category {get; set;} = null!;

        [Required,StringLength(500)]
        public string ProblemDescription { get; set; } = "";
        public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Pending;
        public int? AssignedTechnicianId { get; set; }
        public User? Technician {get; set;}

        [StringLength(20)]
        public string ReferenceNumber {get; set;} = "";
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset? AssignedAtUtc { get; set; }
        public DateTimeOffset? CompletedAtUtc { get; set; }
        public string? CompletionNotes { get; set; } 
    }
}