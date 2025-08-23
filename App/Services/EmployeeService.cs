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

        public async Task<User?> AttachUserToEmployee(int employeeId, int userId)
        {
            var employee = await _context.Employees.FindAsync(employeeId);
            if (employee == null)
                return null;

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return null;
            
            user.EmployeeId = employeeId;
            _context.Users.Update(user);

            await _context.SaveChangesAsync();
            user.Employee = employee;
            return user;
        }
    }
}
