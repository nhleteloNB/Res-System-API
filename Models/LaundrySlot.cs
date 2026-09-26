using System.ComponentModel.DataAnnotations;

namespace ResAPI.Models
{
    public class LaundrySlot
    {
        public int Id {get; set;}

        [Required]
        public int WasherNumber {get; set;}

        [Required]
        public bool IsAvailable {get; set;} = true;

        public ICollection<LaundryRequest> LaundryRequests { get; set; } = new List<LaundryRequest>();
    }
}