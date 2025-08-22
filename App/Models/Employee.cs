namespace EPAPI.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public int CompanyTenureMonths { get; set; }
        public int TimeInCurrentRoleMonths { get; set; }
        public required string JobLevel { get; set; } // e.g. Intern, Junior, Senior, etc.
        public required string CareerTrack { get; set; } // e.g. Technical, Management
        public ICollection<PerformanceReview> PerformanceReviews { get; set; } = new List<PerformanceReview>();
    }
}
