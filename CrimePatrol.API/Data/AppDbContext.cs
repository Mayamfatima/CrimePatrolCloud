using CrimePatrol.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CrimePatrol.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<FIRReport> FIRReports
        { get; set; }

        public DbSet<EvidenceFile> EvidenceFiles
        { get; set; }

        public DbSet<OTPVerification>
            OTPVerifications
        { get; set; }
    }
}