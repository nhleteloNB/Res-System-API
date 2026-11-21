using System.ComponentModel.DataAnnotations;
using ResAPI.Models;

namespace ResAPI.DTOs
{
    public class UpdateUserDTO
    {
        [StringLength(100)]
        public string? PhoneNumber {get; set;}
        public bool? IsActive {get; set;}
    }

    public class UserDTO
    {
        public int Id {get; set;}
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public TechnicianTrade? Trade { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

    public class SetAvailabilityDTO
    {
        public bool? IsAvailable { get; set; }
    }
}