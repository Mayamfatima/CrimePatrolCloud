namespace CrimePatrol.Web.Models
{
    public class AdminStatsViewModel
    {
        public int TotalUsers { get; set; }

        public int TotalCases { get; set; }

        public int PendingCases { get; set; }

        public int ResolvedCases { get; set; }
    }
}
