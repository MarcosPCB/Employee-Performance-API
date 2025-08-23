using EPAPI.Data;
using EPAPI.Services;
using EPAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using EPAPI.Models;
using EPAPI.Models.DTOs;

namespace EPAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IGrowthCalculatorService _growthCalculatorService; // Changed to interface
        private readonly IEmployeeService _employeeService; // Changed to interface

        public EmployeeController(AppDbContext context, IGrowthCalculatorService growthCalculatorService, IEmployeeService employeeService) // Changed to interface
        {
            _context = context;
            _growthCalculatorService = growthCalculatorService;
            _employeeService = employeeService;
        }

        [HttpGet("all")]
        [Authorize(Roles = "Manager,HR,Collaborator")] // Added Collaborator
        public async Task<ActionResult<IEnumerable<Employee>>> GetAllEmployees()
        {
            if (User.IsInRole("Manager") || User.IsInRole("HR"))
            {
                var employees = await _employeeService.GetAllEmployees();
                return Ok(employees);
            }

            if (User.IsInRole("Collaborator"))
            {
                var userEmployeeIdClaim = User.FindFirst("employeeId")?.Value;
                if (userEmployeeIdClaim != null && int.TryParse(userEmployeeIdClaim, out int userEmployeeId))
                {
                    var employee = await _context.Employees.FindAsync(userEmployeeId);
                    if (employee != null)
                    {
                        return Ok(new List<Employee> { employee });
                    }
                }
                // Return empty list if collaborator has no linked employee or employee not found
                return Ok(new List<Employee>());
            }

            return Forbid(); // Should not be reached if roles are correctly configured
        }

        [HttpGet("{employeeId}")]
        [Authorize(Roles = "HR,Manager,Director,Collaborator")] // Adjust roles as needed
        public async Task<ActionResult<Employee>> GetEmployeeById(int employeeId)
        {
            var employee = await _context.Employees.FindAsync(employeeId);

            if (employee == null)
            {
                return NotFound();
            }

            // Collaborators can only view their own data
            if (User.IsInRole("Collaborator"))
            {
                var userEmployeeIdClaim = User.FindFirst("employeeId")?.Value;
                if (userEmployeeIdClaim == null || int.Parse(userEmployeeIdClaim) != employeeId)
                {
                    return Forbid();
                }
            }

            return Ok(employee);
        }

        [HttpPost("create")]
        [Authorize(Roles = "HR,Manager")] // Only HR and Managers can create employees
        public async Task<ActionResult<Employee>> CreateEmployee(CreateEmployeeRequest request)
        {
            if (await _context.Employees.AnyAsync(e => e.Email == request.Email))
            {
                return BadRequest(new { message = "Email already registered" });
            }

            var employee = new Employee
            {
                FullName = request.FullName,
                Email = request.Email,
                CompanyTenureMonths = request.CompanyTenureMonths,
                TimeInCurrentRoleMonths = request.TimeInCurrentRoleMonths,
                CareerTrack = request.CareerTrack,
                JobLevel = request.JobLevel
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return Ok(employee);
        }

        [HttpPut("{employeeId}/attach-user/{userId}")]
        [Authorize(Roles = "HR,Manager")] // Only HR and Managers can attach users
        public async Task<IActionResult> AttachUserToEmployee(int employeeId, int userId)
        {
            var user = await _employeeService.AttachUserToEmployee(employeeId, userId);
            if (user == null)
            {
                return NotFound(new { message = "Employee or User not found" });
            }
            return Ok(new { message = "User attached to employee successfully" });
        }
    }
}
