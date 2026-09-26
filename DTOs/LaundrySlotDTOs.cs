using System.ComponentModel.DataAnnotations;

namespace ResAPI.DTOs
{
    public class CreateLaundrySlotDTO
    {
        [Required]
        public int WasherNumber {get; set;}

        [Required]
        public bool IsAvailable {get; set;} = true;
    }

    public class UpdateLaundrySlotDTO
    {
        public int? WasherNumber {get; set;}
        public bool? IsAvailable {get; set;}
    }

    public class LaundrySlotDTO
    {
        public int Id {get; set;}
        public int WasherNumber {get; set;}
        public bool IsAvailable {get; set;}
    }
}