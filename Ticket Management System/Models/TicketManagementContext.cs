using Microsoft.EntityFrameworkCore;

namespace Ticket_Management_System.Models
{
    public class TicketManagementContext : DbContext
    {
        public TicketManagementContext(DbContextOptions<TicketManagementContext> options)
            : base(options) { }


        public DbSet<Role> Roles => Set<Role>();

        public DbSet<User> Users => Set<User>();

        public DbSet<Ticket> Tickets => Set<Ticket>();

        public DbSet<TicketComment> Ticket_Comments => Set<TicketComment>();

        public DbSet<TicketStatusLog> Ticket_Status_Logs => Set<TicketStatusLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.Role_Id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.CreatedBy)
                .WithMany()
                .HasForeignKey(t => t.Created_By)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.AssignedTo)
                .WithMany()
                .HasForeignKey(t => t.Assigned_To)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<TicketComment>()
                .HasOne(tc => tc.Ticket)
                .WithMany()
                .HasForeignKey(tc => tc.Ticket_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TicketComment>()
                .HasOne(tc => tc.User)
                .WithMany()
                .HasForeignKey(tc => tc.User_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TicketStatusLog>()
                .HasOne(ts => ts.Ticket)
                .WithMany()
                .HasForeignKey(ts => ts.Ticket_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TicketStatusLog>()
                .HasOne(ts => ts.ChangedBy)
                .WithMany()
                .HasForeignKey(ts => ts.Changed_By)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}