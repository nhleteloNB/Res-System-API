using System.ComponentModel.DataAnnotations;

namespace ResAPI.Models
{

    public enum UserRole
    {
        Admin,
        Manager,
        Technician,
        Washer
    }

    public enum TechnicianTrade
    {
        Electrician,
        Plumber,
        Mechanic,
        General
    }
    public class User
    {
        public int Id {get; set;}

        [Required, StringLength(20)]
        public string Username {get; set;} = string.Empty;

        [Required]
        public string PasswordHash {get; set;} = string.Empty;

        [Required, StringLength(100)]
        public string FullName {get; set;} = string.Empty;

        [Required, StringLength(10)]
        public string PhoneNumber {get; set;} = string.Empty;

        [Required]
        public UserRole Role {get; set;}
        public TechnicianTrade? Trade {get; set;}
        public bool IsActive {get; set;} = true;
        public bool IsAvailable {get; set;} = true;
        public DateTime CreatedAt {get; set;} = DateTime.UtcNow;

        public ICollection<MaintenanceRequest> AssignedRequests {get; set;} = new List<MaintenanceRequest>();
        public ICollection<LaundryRequest> AssignedLaundryRequests {get; set;} = new List<LaundryRequest>();
        public ICollection<Announcement> Announcements {get; set;} = new List<Announcement>();
    }
}