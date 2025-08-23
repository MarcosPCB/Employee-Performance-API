using EPAPI.Models;
using EPAPI.Services;
using EPAPI.Services.Interfaces;
using System.Threading.Tasks;

namespace EPAPI.Tests
{
    public class GrowthCalculatorServiceTests
    {
        private readonly Mock<IJobLevelService> _jobLevelServiceMock;
        private readonly Mock<IPerformanceService> _performanceServiceMock;
        private readonly GrowthCalculatorService _growthCalculatorService;

        public GrowthCalculatorServiceTests()
        {
            _jobLevelServiceMock = new Mock<IJobLevelService>();
            _performanceServiceMock = new Mock<IPerformanceService>();
            _growthCalculatorService = new GrowthCalculatorService(_jobLevelServiceMock.Object, _performanceServiceMock.Object);
        }

        [Fact]
        public async Task CalculateGrowthPotential_ShouldReturnZero_WhenNoNextJobLevel()
        {
            // Arrange
            var employee = new Employee { FullName = "Test", Email = "test@test.com", JobLevel = "Manager", CareerTrack = "Technical" };
            _jobLevelServiceMock.Setup(s => s.GetNextJobLevel(employee.JobLevel)).ReturnsAsync((string)null);

            // Act
            var result = await _growthCalculatorService.CalculateGrowthPotential(employee);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public async Task CalculateGrowthPotential_ShouldReturnCorrectPotential()
        {
            // Arrange
            var employee = new Employee { FullName = "Test", Email = "test@test.com", JobLevel = "Junior", CareerTrack = "Technical" };
            _jobLevelServiceMock.Setup(s => s.GetNextJobLevel(employee.JobLevel)).ReturnsAsync("Mid");
            _jobLevelServiceMock.Setup(s => s.GetTargetScoreForJobLevel("Mid")).ReturnsAsync(3.5);
            _performanceServiceMock.Setup(s => s.GetCurrentAverageScore(employee)).ReturnsAsync(2.8);

            // Act
            var result = await _growthCalculatorService.CalculateGrowthPotential(employee);

            // Assert
            Assert.Equal(0.7, result, 1);
        }

        [Fact]
        public async Task CalculateTimeToNextRole_ShouldReturnZero_WhenAlreadyAtOrAboveTarget()
        {
            // Arrange
            var employee = new Employee { FullName = "Test", Email = "test@test.com", JobLevel = "Junior", CareerTrack = "Technical" };
            _jobLevelServiceMock.Setup(s => s.GetNextJobLevel(employee.JobLevel)).ReturnsAsync("Mid");
            _jobLevelServiceMock.Setup(s => s.GetTargetScoreForJobLevel("Mid")).ReturnsAsync(3.5);
            _performanceServiceMock.Setup(s => s.GetCurrentAverageScore(employee)).ReturnsAsync(3.6);

            // Act
            var result = await _growthCalculatorService.CalculateTimeToNextRole(employee);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public async Task CalculateTimeToNextRole_ShouldReturnCorrectMonths()
        {
            // Arrange
            var employee = new Employee { FullName = "Test", Email = "test@test.com", JobLevel = "Junior", CareerTrack = "Technical" };
            _jobLevelServiceMock.Setup(s => s.GetNextJobLevel(employee.JobLevel)).ReturnsAsync("Mid");
            _jobLevelServiceMock.Setup(s => s.GetTargetScoreForJobLevel("Mid")).ReturnsAsync(3.5);
            _performanceServiceMock.Setup(s => s.GetCurrentAverageScore(employee)).ReturnsAsync(2.5);
            // Improvement needed: 1.0. Cycles needed: Ceiling(1.0 / 2.0) = 1. Months: 1 * 6 = 6.

            // Act
            var result = await _growthCalculatorService.CalculateTimeToNextRole(employee);

            // Assert
            Assert.Equal(6, result);
        }
    }
}
