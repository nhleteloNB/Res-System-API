using System.ComponentModel.DataAnnotations;
using ResAPI.Models;

namespace ResAPI.DTOs
{
    public class CreateMaintenanceRequestDTO
    {
        [Required]
        public int UnitId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required,StringLength(500)]
        public string ProblemDescription { get; set; } = "";
    }

    public class UpdateMaintenanceRequestDTO
    {
        public MaintenanceStatus? Status { get; set; }
        public int? AssignedTechnicianId { get; set; }
        public string? CompletionNotes { get; set; } 
    }

    public class MaintenanceRequestDTO
    {
        public int Id {get; set;}
        public string RoomNumber { get; set; } = "";
        public string CategoryName {get; set;} = "";
        public string ProblemDescription { get; set; } = "";
        public MaintenanceStatus Status { get; set; }
        public string TechnicianName {get; set;} = "";
        public string ReferenceNumber {get; set;} = "";
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset? AssignedAtUtc { get; set; }
        public DateTimeOffset? CompletedAtUtc { get; set; }
        public string? CompletionNotes { get; set; } 
    }
}