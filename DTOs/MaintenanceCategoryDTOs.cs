using System.ComponentModel.DataAnnotations;


namespace ResAPI.DTOs
{
    public class CreateMaintenanceCategoryDTO
    {
        [Required,StringLength(50)]
        public string Name {get; set;} = "";
    }

    public class UpdateMaintenanceCategoryDTO
    {
        [Required,StringLength(50)]
        public string Name {get; set;} = "";
    }

    public class MaintenanceCategoryDTO
    {
        public int Id {get; set;}
        public string Name {get; set;} = "";
    }
}