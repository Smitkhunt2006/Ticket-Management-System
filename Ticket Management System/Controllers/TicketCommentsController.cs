using Ticket_Management_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Ticket_Management_System.Controllers
{
    [ApiController]
    [Authorize]
    public class TicketCommentsController : ControllerBase
    {
        private readonly TicketManagementContext _context;


        public TicketCommentsController(TicketManagementContext context)

        {
            _context = context;

        }

        [HttpPost("tickets/{id}/comments")]
        public async Task<IActionResult> AddComment(int id, [FromBody] string comment)
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);


            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)

                return NotFound();


            var c = new TicketComment
            {
                Ticket_Id = id,

                User_Id = userId,
                Comment = comment,
                Created_At = DateTime.Now
            };


            _context.Ticket_Comments.Add(c);
            await _context.SaveChangesAsync();


            return Ok(await BuildResponse(c.Id));
        }

        [HttpGet("tickets/{id}/comments")]
        public async Task<IActionResult> GetComments(int id)
        {
            var data = await _context.Ticket_Comments
                .Where(c => c.Ticket_Id == id)
                .OrderBy(c => c.Created_At)
                .Select(c => new

                {
                    id = c.Id,
                    comment = c.Comment,
                    user = new
                    {
                        id = c.User.Id,
                        name = c.User.Name,
                        email = c.User.Email,
                        role = new
                        {
                            id = c.User.Role.Id,
                            name = c.User.Role.Name
                        },
                        created_at = c.User.Created_At
                    },
                    created_at = c.Created_At
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpPatch("comments/{id}")]
        public async Task<IActionResult> UpdateComment(int id, [FromBody] string comment)

        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            var existing = await _context.Ticket_Comments.FindAsync(id);

            if (existing == null)
                return NotFound();

            if (existing.User_Id != userId && role != "MANAGER")
                return Forbid();

            existing.Comment = comment;

            await _context.SaveChangesAsync();

            return Ok(await BuildResponse(id));
        }

        [HttpDelete("comments/{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);

            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            var comment = await _context.Ticket_Comments.FindAsync(id);
            if (comment == null)
                return NotFound();

            if (comment.User_Id != userId && role != "MANAGER")
                return Forbid();


            _context.Ticket_Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<object> BuildResponse(int commentId)

        {
            return await _context.Ticket_Comments
                .Include(c => c.User).ThenInclude(u => u.Role)
                .Where(c => c.Id == commentId)
                .Select(c => new
                {
                    id = c.Id,
                    comment = c.Comment,
                    user = new
                    {
                        id = c.User.Id,
                        name = c.User.Name,
                        email = c.User.Email,
                        role = new
                        {
                            id = c.User.Role.Id,
                            name = c.User.Role.Name
                        },
                        created_at = c.User.Created_At
                    },
                    created_at = c.Created_At
                })
                .FirstAsync();
        }
    }
}