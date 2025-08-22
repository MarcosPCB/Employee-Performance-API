using EPAPI.Models;
using System.Threading.Tasks;

namespace EPAPI.Services.Interfaces
{
    public interface IGrowthCalculatorService
    {
        Task<double> CalculateGrowthPotential(Employee employee);
        Task<double> CalculateTimeToNextRole(Employee employee, int reviewCycleMonths = 6);
    }
}
