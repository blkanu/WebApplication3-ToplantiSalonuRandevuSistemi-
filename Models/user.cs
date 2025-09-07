namespace WebApplication3.Models
{
    public enum Role { SuperAdmin, Admin, User, UstMakam }

    public class User
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string Email { get; set; }
        public Role Role { get; set; }
        public bool IsActive { get; set; }
    }
}

