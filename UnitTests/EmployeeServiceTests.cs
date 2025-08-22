using EPAPI.Data;
using EPAPI.Models;
using EPAPI.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EPAPI.Tests
{
    public class EmployeeServiceTests
    {
        private readonly AppDbContext _context;
        private readonly EmployeeService _employeeService;

        public EmployeeServiceTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;
            _context = new AppDbContext(options);
            _employeeService = new EmployeeService(_context);
        }

        private void SeedDatabase(List<Employee> employees)
        {
            _context.Employees.AddRange(employees);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetAllEmployees_ShouldReturnAllEmployees()
        {
            // Arrange
            var employees = new List<Employee>
            {
                new Employee { Id = 1, FullName = "Alice", Email = "alice@example.com", JobLevel = "Junior", CareerTrack = "Technical", CompanyTenureMonths = 12, TimeInCurrentRoleMonths = 6 },
                new Employee { Id = 2, FullName = "Bob", Email = "bob@example.com", JobLevel = "Mid", CareerTrack = "Management", CompanyTenureMonths = 24, TimeInCurrentRoleMonths = 12 }
            };
            SeedDatabase(employees);

            // Act
            var result = await _employeeService.GetAllEmployees();

            // Assert
            Assert.Equal(2, result.Count());
        }
    }
}
