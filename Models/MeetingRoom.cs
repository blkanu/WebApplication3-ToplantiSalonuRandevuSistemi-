using WebApplication3.Enums;
namespace WebApplication3.Models
    
{

  public enum RoomStatus { Aktif, Pasif}

    public class MeetingRoom
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public RoomStatus Status { get; set; } = RoomStatus.Aktif;
    }
    
}

