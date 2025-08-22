using EPAPI.Models;
using EPAPI.Services.Interfaces; // Added
using System;
using System.Threading.Tasks;

namespace EPAPI.Services
{
    public class GrowthCalculatorService : IGrowthCalculatorService // Implements interface
    {
        private readonly IJobLevelService _jobLevelService; // Changed to interface
        private readonly IPerformanceService _performanceService; // Changed to interface

        public GrowthCalculatorService(IJobLevelService jobLevelService, IPerformanceService performanceService) // Changed to interface
        {
            _jobLevelService = jobLevelService;
            _performanceService = performanceService;
        }

        /// <summary>
        /// Calculates the growth potential of an employee.
        /// The growth potential is the difference between the target score for the next job level and the current average score.
        /// </summary>
        public async Task<double> CalculateGrowthPotential(Employee employee)
        {
            var nextJobLevelName = await _jobLevelService.GetNextJobLevel(employee.JobLevel);
            if (nextJobLevelName == null)
            {
                return 0; 
            }

            var targetScore = await _jobLevelService.GetTargetScoreForJobLevel(nextJobLevelName);
            var currentAverage = await _performanceService.GetCurrentAverageScore(employee);

            return Math.Max(0, targetScore - currentAverage);
        }

        /// <summary>
        /// Calculates the estimated time in months for an employee to reach the next job level.
        /// The calculation is based on the assumption that an employee can improve by up to 2 frequency points per review cycle.
        /// The default review cycle is 6 months.
        /// </summary>
        public async Task<double> CalculateTimeToNextRole(Employee employee, int reviewCycleMonths = 6)
        {
            var nextJobLevelName = await _jobLevelService.GetNextJobLevel(employee.JobLevel);
            if (nextJobLevelName == null)
            {
                return 0; 
            }

            var targetScore = await _jobLevelService.GetTargetScoreForJobLevel(nextJobLevelName);
            var currentAverage = await _performanceService.GetCurrentAverageScore(employee);

            if (currentAverage >= targetScore)
            {
                return 0;
            }

            double improvementNeeded = targetScore - currentAverage;
            double improvementPerCycle = 2.0; // As per the challenge
            double cyclesNeeded = Math.Ceiling(improvementNeeded / improvementPerCycle);

            return cyclesNeeded * reviewCycleMonths;
        }
    }
}
