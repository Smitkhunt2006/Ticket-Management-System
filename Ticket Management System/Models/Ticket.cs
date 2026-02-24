namespace Ticket_Management_System.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string Priority { get; set; } = null!;

        public int Created_By { get; set; }

        public int? Assigned_To { get; set; }
        public DateTime Created_At { get; set; }

        public User CreatedBy { get; set; } = null!;
        public User? AssignedTo { get; set; }
    }
}