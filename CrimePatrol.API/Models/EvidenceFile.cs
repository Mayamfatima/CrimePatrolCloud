namespace CrimePatrol.API.Models
{
    public class EvidenceFile
    {
        public int Id { get; set; }

        public int FIRReportId { get; set; }

        public string FileUrl { get; set; }

        public FIRReport FIRReport { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;
    }
}
