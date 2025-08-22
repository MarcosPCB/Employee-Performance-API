using EPAPI.Models;
using System.Threading.Tasks;

namespace EPAPI.Services.Interfaces
{
    public interface IPerformanceService
    {
        Task<double> GetCurrentAverageScore(Employee employee);
    }
}
