namespace EPAPI.Models.DTOs
{
    public class CreateEmployeeRequest
    {
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public int CompanyTenureMonths { get; set; }
        public int TimeInCurrentRoleMonths { get; set; }
        public required string JobLevel { get; set; } // e.g. Intern, Junior, Senior, etc.
        public required string CareerTrack { get; set; } // e.g. Technical, Management
    }
}