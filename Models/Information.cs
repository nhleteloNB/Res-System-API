using System.ComponentModel.DataAnnotations;

namespace ResAPI.Models
{
    public enum InformationSection
    {
        OfficeInfo,
        Contacts,
        OfficeHours,
        ResidenceRules
    }
    public class Information
    {
        public int Id {get; set;}

        [Required]
        public InformationSection Section {get; set;}

        [Required,StringLength(100)]
        public string Title {get; set;} = "";

        [Required,StringLength(1000)]
        public string Content {get; set;} = "";
    }
}