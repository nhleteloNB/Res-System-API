using System.ComponentModel.DataAnnotations;

namespace ResAPI.Models
{
    public class MaintenanceCategory
    {
        public int Id {get; set;}

        [Required,StringLength(50)]
        public string Name {get; set;} = "";

        public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
    }
}