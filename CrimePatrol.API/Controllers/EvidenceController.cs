using CrimePatrol.API.Data;
using CrimePatrol.API.Models;
using CrimePatrol.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrimePatrol.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EvidenceController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly AzureBlobService _blobService;

        public EvidenceController(
            AppDbContext context,
            AzureBlobService blobService)
        {
            _context = context;
            _blobService = blobService;
        }

        // =========================
        // UPLOAD EVIDENCE
        // =========================

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(
        [FromForm] IFormFile file,
        [FromForm] int firId)
        {
            // =========================
            // VALIDATION
            // =========================

            if (file == null || file.Length == 0)
            {
                return BadRequest(
                    "No file uploaded");
            }

            // =========================
            // CHECK FIR EXISTS
            // =========================

            var fir =
                await _context.FIRReports
                .FindAsync(firId);

            if (fir == null)
            {
                return NotFound(
                    "FIR not found");
            }

            // =========================
            // UPLOAD TO AZURE BLOB
            // =========================

            string fileUrl =
                await _blobService
                .UploadFileAsync(file);

            // =========================
            // SAVE DATABASE
            // =========================

            EvidenceFile evidence =
                new EvidenceFile
                {
                    FIRReportId = firId,
                    FileUrl = fileUrl
                };

            _context.EvidenceFiles
                .Add(evidence);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Evidence uploaded successfully",
                FileUrl = fileUrl
            });

        }
        [HttpGet("fir/{firId}")]
        public async Task<IActionResult> GetEvidenceByFIR(
               int firId)
        {
            var evidence =
                await _context.EvidenceFiles
                .Where(x => x.FIRReportId == firId)
                .ToListAsync();

            return Ok(evidence);
        }
    }
}