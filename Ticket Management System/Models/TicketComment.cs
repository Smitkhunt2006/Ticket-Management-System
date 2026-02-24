namespace Ticket_Management_System.Models
{
    public class TicketComment
    {
        public int Id { get; set; }
        public int Ticket_Id { get; set; }
        public int User_Id { get; set; }
        public string Comment { get; set; } = null!;

        public DateTime Created_At { get; set; }

        public Ticket Ticket { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}