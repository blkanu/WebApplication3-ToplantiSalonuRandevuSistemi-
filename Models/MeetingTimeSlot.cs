using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models
{
    public class MeetingTimeSlot
    {
        public int Id { get; set; }

        [Required]
        public int MeetingId { get; set; }
        public Meeting Meeting { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }
    }
}
