using CrimePatrol.API.Data;
using CrimePatrol.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrimePatrol.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // USERS
        // =========================

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        [HttpGet("user/{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        // 🔥 FIXED UPDATE (USES DTO)
        public class UpdateUserDto
        {
            public string FullName { get; set; }
            public string Email { get; set; }
            public string Role { get; set; }
        }

        [HttpPut("user/{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto updated)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            user.FullName = updated.FullName;
            user.Email = updated.Email;
            user.Role = updated.Role;

            await _context.SaveChangesAsync();

            return Ok(new { message = "User updated successfully" });
        }

        [HttpDelete("user/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User deleted" });
        }

        // =========================
        // OFFICERS
        // =========================

        [HttpGet("officers")]
        public async Task<IActionResult> GetOfficers()
        {
            var officers = await _context.Users
                .Where(x => x.Role == "Officer")
                .ToListAsync();

            return Ok(officers);
        }

        // =========================
        // REPORTS
        // =========================

        [HttpDelete("report/{id}")]
        public async Task<IActionResult> DeleteReport(int id)
        {
            var report = await _context.FIRReports.FindAsync(id);

            if (report == null)
                return NotFound();

            _context.FIRReports.Remove(report);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Report deleted" });
        }
    }
}