namespace Ticket_Management_System.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public int Role_Id { get; set; }
        public DateTime Created_At { get; set; }

        public Role Role { get; set; } = null!;
    }
}