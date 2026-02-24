using Ticket_Management_System.Models;
using Ticket_Management_System.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Ticket_Management_System.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly TicketManagementContext _context;


        public TicketsController(TicketManagementContext context)

        {
            _context = context;
        }

        [HttpPost]
        [Authorize(Roles = "USER,MANAGER")]
        public async Task<IActionResult> Create([FromBody] CreateTicketDto dto)

        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);


            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                Status = "OPEN",
                Created_By = userId,
                Created_At = DateTime.Now
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            ticket = await _context.Tickets
                .Include(t => t.CreatedBy).ThenInclude(u => u.Role)
                .Include(t => t.AssignedTo).ThenInclude(u => u.Role)
                .FirstAsync(t => t.Id == ticket.Id);


            return Ok(BuildResponse(ticket));
        }

        [HttpGet]
        public async Task<IActionResult> GetTickets()
        {
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var userId = int.Parse(User.FindFirst("UserId")!.Value);

            IQueryable<Ticket> query = _context.Tickets
                .Include(t => t.CreatedBy).ThenInclude(u => u.Role)
                .Include(t => t.AssignedTo).ThenInclude(u => u.Role);

            if (role == "SUPPORT")
                query = query.Where(t => t.Assigned_To == userId);

            if (role == "USER")
                query = query.Where(t => t.Created_By == userId);

            var tickets = await query.ToListAsync();

            return Ok(tickets.Select(t => BuildResponse(t)));
        }


        [HttpPatch("{id}/assign")]
        [Authorize(Roles = "MANAGER,SUPPORT")]
        public async Task<IActionResult> Assign(int id, [FromBody] int assignedTo)
        {
            var ticket = await _context.Tickets
                .Include(t => t.CreatedBy).ThenInclude(u => u.Role)
                .Include(t => t.AssignedTo).ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
                return NotFound();

            var userExists = await _context.Users.AnyAsync(u => u.Id == assignedTo);
            if (!userExists)
                return BadRequest();


            ticket.Assigned_To = assignedTo;
            await _context.SaveChangesAsync();

            ticket = await _context.Tickets
                .Include(t => t.CreatedBy).ThenInclude(u => u.Role)
                .Include(t => t.AssignedTo).ThenInclude(u => u.Role)
                .FirstAsync(t => t.Id == id);

            return Ok(BuildResponse(ticket));
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = "MANAGER,SUPPORT")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)

        {
            var ticket = await _context.Tickets
                .Include(t => t.CreatedBy).ThenInclude(u => u.Role)
                .Include(t => t.AssignedTo).ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
                return NotFound();

            var userId = int.Parse(User.FindFirst("UserId")!.Value);

            _context.Ticket_Status_Logs.Add(new TicketStatusLog
            {
                Ticket_Id = id,
                Old_Status = ticket.Status,
                New_Status = status,
                Changed_By = userId,
                Changed_At = DateTime.Now
            });

            ticket.Status = status;
            await _context.SaveChangesAsync();

            ticket = await _context.Tickets
                .Include(t => t.CreatedBy).ThenInclude(u => u.Role)
                .Include(t => t.AssignedTo).ThenInclude(u => u.Role)
                .FirstAsync(t => t.Id == id);

            return Ok(BuildResponse(ticket));

        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "MANAGER")]
        public async Task<IActionResult> Delete(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
                return NotFound();

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private object BuildResponse(Ticket ticket)

        {
            return new
            {
                id = ticket.Id,
                title = ticket.Title,
                description = ticket.Description,
                status = ticket.Status,
                priority = ticket.Priority,
                created_by = new
                {
                    id = ticket.CreatedBy.Id,
                    name = ticket.CreatedBy.Name,
                    email = ticket.CreatedBy.Email,
                    role = new
                    {
                        id = ticket.CreatedBy.Role.Id,
                        name = ticket.CreatedBy.Role.Name
                    },
                    created_at = ticket.CreatedBy.Created_At
                },
                assigned_to = ticket.AssignedTo == null ? null : new
                {
                    id = ticket.AssignedTo.Id,
                    name = ticket.AssignedTo.Name,
                    email = ticket.AssignedTo.Email,
                    role = new
                    {
                        id = ticket.AssignedTo.Role.Id,
                        name = ticket.AssignedTo.Role.Name
                    },
                    created_at = ticket.AssignedTo.Created_At
                },
                created_at = ticket.Created_At
            };
        }
    }
}