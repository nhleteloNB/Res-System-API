using System.ComponentModel.DataAnnotations;

namespace ResAPI.DTOs.Auth
{
public class LoginDto
    {
        [Required,StringLength(10)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}