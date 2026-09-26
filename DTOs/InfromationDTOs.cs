using System.ComponentModel.DataAnnotations;
using ResAPI.Models;

namespace ResAPI.DTOs
{
    public class CreateInformationDTO
    {
        [Required]
        public InformationSection Section {get; set;}

        [Required,StringLength(100)]
        public string Title {get; set;} = "";

        [Required,StringLength(1000)]
        public string Content {get; set;} = "";
    }

    public class UpdateInformationDTO
    {
        public InformationSection? Section {get; set;}

        [StringLength(100)]
        public string? Title {get; set;}

        [StringLength(1000)]
        public string? Content {get; set;}
    }

    public class InformationDTO
    {
        public int Id {get; set;}
        public InformationSection Section {get; set;}
        public string Title {get; set;} = "";
        public string Content {get; set;} = "";
    }
}