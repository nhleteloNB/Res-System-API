using System.ComponentModel.DataAnnotations;
using ResAPI.Models;

namespace ResAPI.DTOs
{
    public class CreateAnnouncementDTO
    {
        [Required]
        public AnnouncementCategory Category { get; set; }

        [Required, StringLength(100)]
        public string Title {get; set;} = "";

        [Required, StringLength(500)]
        public string Body {get; set;} = "";

        [Required]
        public bool IsPublished { get; set; }

        [Required]
        public int CreatedByStaffId {get; set;}
    }

    public class UpdateAnnouncementDTO
    {
        public AnnouncementCategory? Category { get; set; }

        [StringLength(100)]
        public string? Title {get; set;}

        [StringLength(500)]
        public string? Body {get; set;}
        public bool? IsPublished { get; set; }
    }

    public class AnnouncementDTO
    {
        public int Id {get; set;}
        public AnnouncementCategory Category { get; set; }
        public string Title {get; set;} = "";
        public string Body {get; set;} = "";
        public DateTimeOffset PublishFromUtc {get; set;}
        public bool IsPublished { get; set; }
        public string CreatedBy {get; set;} = "";
    }
}