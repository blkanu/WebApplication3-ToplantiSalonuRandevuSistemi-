using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models
{
    public enum MeetingStatus { Beklemede, Onaylandi, Reddedildi, Iptal }
    public enum PriorityLevel { Normal, UstMakam }

    public class Meeting
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Toplantı başlığı zorunludur.")]
        public string Title { get; set; } = string.Empty;
        [Required(ErrorMessage = "Toplantı gündemi zorunludur.")]
        public string Agenda { get; set; } =string.Empty;
        public int OwnerId { get; set; }
        public User Owner { get; set; } = null!; 
        public int RoomId { get; set; }
        public MeetingRoom Room { get; set; } = null!;
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public MeetingStatus Status { get; set; }
        public PriorityLevel PriorityLevel { get; set; }

        public ICollection<MeetingTimeSlot> TimeSlots { get; set; }
        
        public ICollection<MeetingDecision> Decisions { get; set; } = new List<MeetingDecision>();


    }
}
