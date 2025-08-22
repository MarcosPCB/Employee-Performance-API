using EPAPI.Data;
using EPAPI.Models;
using EPAPI.Services.Interfaces; // Added
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EPAPI.Services
{
    public class EmployeeService : IEmployeeService // Implements interface
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployees()
        {
            return await _context.Employees.ToListAsync();
        }
    }
}
