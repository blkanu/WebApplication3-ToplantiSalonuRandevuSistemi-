namespace WebApplication3.Models
{
    public class MeetingDecision
    {
        public int Id { get; set; }
        public int MeetingId { get; set; } //foreign key
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now; //kararın verildiği tarih
        public Meeting? Meeting { get; set; }
    }
}

