using System.ComponentModel.DataAnnotations;

namespace ResAPI.Models
{
    public enum AnnouncementCategory
    {
        Water,
        Electricity,
        Maintenance,
        General
    }
    public class Announcement
    {
        public int Id { get; set; }

        [Required]
        public AnnouncementCategory Category { get; set; }

        [Required, StringLength(100)]
        public string Title {get; set;} = "";

        [Required, StringLength(500)]
        public string Body {get; set;} = "";
        public DateTimeOffset PublishFromUtc {get; set;}

        [Required]
        public bool IsPublished { get; set; }

        [Required]
        public int CreatedByStaffId {get; set;}
        public User CreatedByStaff {get; set;} = null!;
    }
}