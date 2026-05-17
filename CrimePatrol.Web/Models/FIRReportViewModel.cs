namespace CrimePatrol.Web.Models
{
    public class FIRReportViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string CrimeType { get; set; }

        public string Location { get; set; }

        public string? Status { get; set; }

        public int UserId { get; set; }
    }
}