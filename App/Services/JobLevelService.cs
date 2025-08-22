using EPAPI.Data;
using EPAPI.Services.Interfaces; // Added
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace EPAPI.Services
{
    public class JobLevelService : IJobLevelService // Implements interface
    {
        private readonly AppDbContext _context;

        public JobLevelService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string?> GetNextJobLevel(string currentJobLevelName)
        {
            var currentJobLevel = await _context.JobLevels
                .FirstOrDefaultAsync(jl => jl.Name == currentJobLevelName);

            if (currentJobLevel == null)
                return null; // Current job level not found

            var nextJobLevel = await _context.JobLevels
                .Where(jl => jl.Order > currentJobLevel.Order)
                .OrderBy(jl => jl.Order)
                .FirstOrDefaultAsync();

            if (nextJobLevel == null)
                return null; // Current job level not found

            return nextJobLevel.Name;
        }

        public async Task<double> GetTargetScoreForJobLevel(string jobLevelName)
        {
            var jobLevel = await _context.JobLevels
                .FirstOrDefaultAsync(jl => jl.Name == jobLevelName);

            return jobLevel?.TargetScore ?? 0;
        }
    }
}
