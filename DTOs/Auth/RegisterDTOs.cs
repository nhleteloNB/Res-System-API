using System.ComponentModel.DataAnnotations;
using ResAPI.Models;

namespace ResAPI.DTOs.Auth
{
    public class RegisterDto
    {
        [Required, StringLength(20)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, StringLength(10)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; }
        public TechnicianTrade? Trade { get; set; }
    }
}