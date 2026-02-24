namespace Ticket_Management_System.Models
{
    public class TicketStatusLog
    {
        public int Id { get; set; }
        public int Ticket_Id { get; set; }
        public string Old_Status { get; set; } = null!;

        public string New_Status { get; set; } = null!;

        public int Changed_By { get; set; }
        public DateTime Changed_At { get; set; }

        public Ticket Ticket { get; set; } = null!;
        public User ChangedBy { get; set; } = null!;
    }
}