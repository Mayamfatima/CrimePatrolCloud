using CrimePatrol.API.Data;
using CrimePatrol.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrimePatrol.API.Controllers
{
    [ApiController]

    [Route("api/[controller]")]
    public class FIRController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FIRController(
            AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET ALL FIRs
        // =========================

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reports =
                await _context.FIRReports
                .ToListAsync();

            return Ok(reports);
        }

        // =========================
        // GET FIR BY ID
        // =========================

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id)
        {
            var report =
                await _context.FIRReports
                .FindAsync(id);

            if (report == null)
            {
                return NotFound();
            }

            return Ok(report);
        }

        // =========================
        // CREATE FIR
        // =========================

        [HttpPost]
        public async Task<IActionResult> Create(
            FIRReport model)
        {
            model.Status = "Pending";

            _context.FIRReports.Add(model);

            await _context.SaveChangesAsync();

            return Ok(model);
        }

        // =========================
        // UPDATE FIR STATUS
        // =========================

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] FIRReport updated)
        {
            var report =
                await _context.FIRReports
                .FindAsync(id);

            if (report == null)
            {
                return NotFound();
            }

            report.Status =
                updated.Status;

            await _context.SaveChangesAsync();

            return Ok(report);
        }

        // =========================
        // DELETE FIR
        // =========================

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(
            int id)
        {
            var report =
                await _context.FIRReports
                .FindAsync(id);

            if (report == null)
            {
                return NotFound();
            }

            _context.FIRReports.Remove(report);

            await _context.SaveChangesAsync();

            return Ok(
                "Deleted Successfully");
        }

        [HttpGet("analytics/location")]
        public async Task<IActionResult> GetFIRByLocation()
        {
            var data = await _context.FIRReports
                .GroupBy(x => x.Location)
                .Select(g => new
                {
                    Location = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return Ok(data);
        }
    }
}