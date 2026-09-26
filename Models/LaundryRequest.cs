using System.ComponentModel.DataAnnotations;

namespace ResAPI.Models
{
    public enum LaundryStatus
    {
        Received,
        Accepted,
        DroppedOff,
        InProgress,
        Completed,
        Collected,
        Cancelled,
        Declined
    }
    public class LaundryRequest
    {
        public int Id {get; set;}
        
        [Required,StringLength(20)]
        public string ReferenceNumber {get; set;} = "";

        [Required]
        public int UnitId {get; set;}
        public Unit Unit {get; set;} = null!;
        public LaundryStatus Status { get; set; } = LaundryStatus.Received;
        public int? SlotId { get; set; }
        public int? AssignedWasherId { get; set; }
        public User? AssignedWasher { get; set; }
        public LaundrySlot LaundrySlot {get; set;} = null!;
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset? AssignedAtUtc { get; set; }
        public DateTimeOffset? DroppedOffAtUtc { get; set; }
        public DateTimeOffset? WashingStartedAtUtc { get; set; }
        public DateTimeOffset? ReadyAtUtc { get; set; }
        public DateTimeOffset? CollectedAtUtc { get; set; }
    }
}