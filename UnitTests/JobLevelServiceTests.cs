using EPAPI.Data;
using EPAPI.Models;
using EPAPI.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EPAPI.Tests
{
    public class JobLevelServiceTests
    {
        private readonly AppDbContext _context;
        private readonly JobLevelService _jobLevelService;

        public JobLevelServiceTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;
            _context = new AppDbContext(options);
            _jobLevelService = new JobLevelService(_context);
        }

        private void SeedDatabase(List<JobLevel> jobLevels)
        {
            _context.JobLevels.AddRange(jobLevels);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetNextJobLevel_ShouldReturnNextLevel_WhenNextLevelExists()
        {
            // Arrange
            var jobLevels = new List<JobLevel>
            {
                new JobLevel { Id = 1, Name = "Junior", Order = 1, TargetScore = 2.5 },
                new JobLevel { Id = 2, Name = "Mid", Order = 2, TargetScore = 3.5 }
            };
            SeedDatabase(jobLevels);

            // Act
            var result = await _jobLevelService.GetNextJobLevel("Junior");

            // Assert
            Assert.Equal("Mid", result);
        }

        [Fact]
        public async Task GetNextJobLevel_ShouldReturnNull_WhenNoNextLevelExists()
        {
            // Arrange
            var jobLevels = new List<JobLevel>
            {
                new JobLevel { Id = 1, Name = "Manager", Order = 5, TargetScore = 5.0 }
            };
            SeedDatabase(jobLevels);

            // Act
            var result = await _jobLevelService.GetNextJobLevel("Manager");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetTargetScoreForJobLevel_ShouldReturnCorrectScore()
        {
            // Arrange
            var jobLevels = new List<JobLevel>
            {
                new JobLevel { Id = 1, Name = "Junior", Order = 1, TargetScore = 2.5 }
            };
            SeedDatabase(jobLevels);

            // Act
            var result = await _jobLevelService.GetTargetScoreForJobLevel("Junior");

            // Assert
            Assert.Equal(2.5, result);
        }
    }
}
