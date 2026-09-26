using System.ComponentModel.DataAnnotations;

namespace ResAPI.Models
{
    public class Unit
    {
        public int Id {get; set;}

        [Required, StringLength(25)]
        public string UnitNumber { get; set; } = "";

        [Required,StringLength(25)]
        public string FloorLevel { get; set; } = "";

        public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
        public ICollection<LaundryRequest> LaundryRequests { get; set; } = new List<LaundryRequest>();
    }
}