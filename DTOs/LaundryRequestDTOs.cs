using System.ComponentModel.DataAnnotations;
using ResAPI.Models;

namespace ResAPI.DTOs
{
    public class CreateLaundryRequestDTO
    {
        [Required]
        public int UnitId {get; set;}
    }

    public class UpdateLaundryRequestDTO
    {
        public LaundryStatus? Status {get; set;}
        public int? AssignedWasherId {get; set;}
        public int? SlotId {get; set;}
    }

    public class LaundryRequestDTO
    {
        public int Id {get; set;}
        public string RoomNumber {get; set;} = "";
        public string FloorLevel {get; set;} = "";
        public int WasherNumber {get; set;}
        public LaundryStatus Status {get; set;}
        public string AssignedWasher {get; set;} = "";
        public string ReferenceNumber {get; set;} = "";
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset? AssignedAtUtc {get; set;}
        public DateTimeOffset? DroppedOffAtUtc { get; set; }
        public DateTimeOffset? WashingStartedAtUtc { get; set; }
        public DateTimeOffset? ReadyAtUtc { get; set; }
        public DateTimeOffset? CollectedAtUtc { get; set; }
    }
}