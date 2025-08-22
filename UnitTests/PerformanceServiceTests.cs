using EPAPI.Data;
using EPAPI.Models;
using EPAPI.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EPAPI.Tests
{
    public class PerformanceServiceTests
    {
        private readonly AppDbContext _context;
        private readonly PerformanceService _performanceService;

        public PerformanceServiceTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;
            _context = new AppDbContext(options);
            _performanceService = new PerformanceService(_context);
        }

        private void SeedDatabase(List<FrequencyPoint> frequencyPoints, List<CareerTrackCategoryWeight> weights)
        {
            _context.FrequencyPoints.AddRange(frequencyPoints);
            _context.CareerTrackCategoryWeights.AddRange(weights);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetCurrentAverageScore_ShouldCalculateCorrectWeightedAverage()
        {
            // Arrange
            var frequencyPoints = new List<FrequencyPoint>
            {
                new FrequencyPoint { Name = "Rarely", Value = 1 },
                new FrequencyPoint { Name = "Frequently", Value = 3 }
            };
            var weights = new List<CareerTrackCategoryWeight>
            {
                new CareerTrackCategoryWeight { CareerTrackName = "Technical", EvaluationCategoryId = 1, Weight = 1.5 },
                new CareerTrackCategoryWeight { CareerTrackName = "Technical", EvaluationCategoryId = 2, Weight = 0.5 }
            };
            SeedDatabase(frequencyPoints, weights);

            var employee = new Employee
            {
                FullName = "Test Employee",
                Email = "test@example.com",
                JobLevel = "Junior",
                CareerTrack = "Technical",
                PerformanceReviews = new List<PerformanceReview>
                {
                    new PerformanceReview
                    {
                        ReviewItems = new List<PerformanceReviewItem>
                        {
                            new PerformanceReviewItem { EvaluationCategoryId = 1, Frequency = "Frequently" }, // Score: 3, Weight: 1.5 -> WeightedScore: 4.5
                            new PerformanceReviewItem { EvaluationCategoryId = 2, Frequency = "Rarely" }      // Score: 1, Weight: 0.5 -> WeightedScore: 0.5
                        }
                    }
                }
            };
            // Total Weighted Score: 4.5 + 0.5 = 5.0
            // Total Weight: 1.5 + 0.5 = 2.0
            // Expected Average: 5.0 / 2.0 = 2.5

            // Act
            var result = await _performanceService.GetCurrentAverageScore(employee);

            // Assert
            Assert.Equal(2.5, result);
        }

        [Fact]
        public async Task GetCurrentAverageScore_ShouldUseDefaultWeightOfOne_WhenWeightIsMissing()
        {
            // Arrange
            var frequencyPoints = new List<FrequencyPoint> { new FrequencyPoint { Name = "Always", Value = 5 } };
            var weights = new List<CareerTrackCategoryWeight>(); // No weights defined
            SeedDatabase(frequencyPoints, weights);

            var employee = new Employee
            {
                FullName = "Test Employee",
                Email = "test@example.com",
                JobLevel = "Junior",
                CareerTrack = "Technical",
                PerformanceReviews = new List<PerformanceReview>
                {
                    new PerformanceReview
                    {
                        ReviewItems = new List<PerformanceReviewItem>
                        {
                            new PerformanceReviewItem { EvaluationCategoryId = 1, Frequency = "Always" } // Score: 5, Weight: 1.0 (default)
                        }
                    }
                }
            };
            // Expected Average: 5.0 / 1.0 = 5.0

            // Act
            var result = await _performanceService.GetCurrentAverageScore(employee);

            // Assert
            Assert.Equal(5.0, result);
        }
    }
}
