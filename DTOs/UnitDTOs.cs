using System.ComponentModel.DataAnnotations;


namespace ResAPI.DTOs
{
    public class CreateUnitDTO
    {
        [Required, StringLength(25)]
        public string UnitNumber { get; set; } = "";

        [Required,StringLength(25)]
        public string FloorLevel { get; set; } = "";
    }

    public class UpdateUnitDTO
    {
        [StringLength(25)]
        public string? UnitNumber { get; set; }

        [StringLength(25)]
        public string? FloorLevel { get; set; }
    }

    public class UnitDTO
    {
        public int Id {get; set;}
        public string UnitNumber { get; set; } = "";
        public string FloorLevel { get; set; } = "";
        public bool HasAccessCode { get; set; }
        public string? AccessCode { get; set; }
    }
}