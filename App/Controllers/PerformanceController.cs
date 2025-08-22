using EPAPI.Data;
using EPAPI.Models;
using EPAPI.Models.DTOs; // Added for DTOs
using EPAPI.Services;
using EPAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EPAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // All endpoints in this controller require authentication by default
    public class PerformanceController : ControllerBase
    {
        private readonly IPerformanceService _performanceService; // Changed to interface
        private readonly IGrowthCalculatorService _growthCalculatorService; // Changed to interface
        private readonly IEmployeeService _employeeService; // Changed to interface
        private readonly AppDbContext _context; // For direct access to Employee data with reviews

        public PerformanceController(
            IPerformanceService performanceService,
            IGrowthCalculatorService growthCalculatorService,
            IEmployeeService employeeService,
            AppDbContext context)
        {
            _performanceService = performanceService;
            _growthCalculatorService = growthCalculatorService;
            _employeeService = employeeService;
            _context = context;
        }

        private async Task<Employee?> GetEmployeeById(int employeeId)
        {
            return await _context.Employees
                                 .Include(e => e.PerformanceReviews)
                                     .ThenInclude(pr => pr.ReviewItems)
                                         .ThenInclude(pri => pri.EvaluationCategory)
                                 .FirstOrDefaultAsync(e => e.Id == employeeId);
        }

        private bool IsUserAuthorizedForEmployee(int employeeId)
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // HR, Manager, Director can view any employee's data
            if (userRole == "HR" || userRole == "Manager" || userRole == "Director")
            {
                return true;
            }

            // Collaborator can only view their own data
            if (userRole == "Collaborator")
            {
                var userEmployeeIdClaim = User.FindFirst("employeeId")?.Value;
                if (userEmployeeIdClaim != null && int.TryParse(userEmployeeIdClaim, out int userEmployeeId))
                {
                    return userEmployeeId == employeeId;
                }
            }

            return false;
        }

        [HttpGet("employee/{employeeId}/history")]
        [Authorize(Roles = "HR,Manager,Director,Collaborator")]
        public async Task<IActionResult> GetEmployeePerformanceHistory(int employeeId)
        {
            if (!IsUserAuthorizedForEmployee(employeeId))
            {
                return Forbid();
            }

            var employee = await GetEmployeeById(employeeId);
            if (employee == null)
            {
                return NotFound($"Employee with ID {employeeId} not found.");
            }

            // Project to DTOs to avoid circular references and control output shape
            var history = employee.PerformanceReviews
                                  .OrderByDescending(pr => pr.ReviewDate)
                                  .Select(pr => new PerformanceReviewHistoryDto
                                  {
                                      ReviewDate = pr.ReviewDate,
                                      ReviewItems = pr.ReviewItems.Select(item => new PerformanceReviewItemDto
                                      {                                          Category = item.EvaluationCategory.Name,
                                          Frequency = item.Frequency
                                      }).ToList()
                                  })
                                  .ToList();

            return Ok(history);
        }

        [HttpGet("employee/{employeeId}/current-score")]
        [Authorize(Roles = "HR,Manager,Director,Collaborator")]
        public async Task<IActionResult> GetEmployeeCurrentScore(int employeeId)
        {
            if (!IsUserAuthorizedForEmployee(employeeId))
            {
                return Forbid();
            }

            var employee = await GetEmployeeById(employeeId);
            if (employee == null)
            {
                return NotFound($"Employee with ID {employeeId} not found.");
            }

            var currentScore = await _performanceService.GetCurrentAverageScore(employee);
            return Ok(new { EmployeeId = employeeId, CurrentAverageScore = currentScore });
        }

        [HttpGet("employee/{employeeId}/growth-potential")]
        [Authorize(Roles = "HR,Manager,Director,Collaborator")]
        public async Task<IActionResult> GetEmployeeGrowthPotential(int employeeId)
        {
            if (!IsUserAuthorizedForEmployee(employeeId))
            {
                return Forbid();
            }

            var employee = await GetEmployeeById(employeeId);
            if (employee == null)
            {
                return NotFound($"Employee with ID {employeeId} not found.");
            }

            var growthPotential = await _growthCalculatorService.CalculateGrowthPotential(employee);
            return Ok(new { EmployeeId = employeeId, GrowthPotential = growthPotential });
        }

        [HttpGet("employee/{employeeId}/time-to-next-role")]
        [Authorize(Roles = "HR,Manager,Director,Collaborator")]
        public async Task<IActionResult> GetEmployeeTimeToNextRole(int employeeId)
        {
            if (!IsUserAuthorizedForEmployee(employeeId))
            {
                return Forbid();
            }

            var employee = await GetEmployeeById(employeeId);
            if (employee == null)
            {
                return NotFound($"Employee with ID {employeeId} not found.");
            }

            var timeToNextRole = await _growthCalculatorService.CalculateTimeToNextRole(employee);
            return Ok(new { EmployeeId = employeeId, EstimatedTimeToNextRoleMonths = timeToNextRole });
        }
    }
}
