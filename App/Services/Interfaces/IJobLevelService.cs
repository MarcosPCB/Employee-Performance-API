using System.Threading.Tasks;

namespace EPAPI.Services.Interfaces
{
    public interface IJobLevelService
    {
        Task<string?> GetNextJobLevel(string currentJobLevelName); // Changed to nullable
        Task<double> GetTargetScoreForJobLevel(string jobLevelName);
    }
}
