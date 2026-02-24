using Ticket_Management_System.Models;
using Ticket_Management_System.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ticket_Management_System.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize(Roles = "MANAGER")]
    public class UsersController : ControllerBase
    {
        private readonly TicketManagementContext _context;


        public UsersController(TicketManagementContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    Role = new
                    {
                        u.Role.Id,
                        u.Role.Name
                    },
                    created_at = u.Created_At
                })
                .ToListAsync();

            return Ok(users);
        }


        [HttpPost]
        public async Task<IActionResult> Create(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { message = "Email already exists." });

            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == dto.Role);

            if (role == null)
                return BadRequest(new { message = "Invalid role." });


            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password,
                Role_Id = role.Id,
                Created_At = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();


            return Ok(new
            {
                user.Id,
                user.Name,
                user.Email,
                Role = new
                {
                    role.Id,
                    role.Name
                },
                created_at = user.Created_At
            });
        }
    }
}