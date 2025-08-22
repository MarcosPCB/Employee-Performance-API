namespace EPAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Email { get; set; }
        public required byte[] PasswordHash { get; set; }
        public required byte[] PasswordSalt { get; set; }
        public required string Role { get; set; }
        public int? EmployeeId { get; set; } // Nullable foreign key
        public Employee? Employee { get; set; } // Navigation property
    }
}
