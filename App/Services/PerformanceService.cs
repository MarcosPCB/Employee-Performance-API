using EPAPI.Data;
using EPAPI.Models;
using EPAPI.Services.Interfaces; // Added
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EPAPI.Services
{
    /// <summary>
    /// This service is responsible for calculating employee performance scores.
    /// The design is generic and can be extended to support other types of evaluation categories.
    /// To add a new evaluation category, you need to:
    /// 1. Add a new EvaluationCategory to the database.
    /// 2. Add a new CareerTrackCategoryWeight to define the weight of the new category for each career track.
    /// 3. When creating a PerformanceReview, add a PerformanceReviewItem with the new category and the score.
    /// The service will then automatically include the new category in the calculation of the average score.
    /// </summary>
    public class PerformanceService : IPerformanceService // Implements interface
    {
        private readonly AppDbContext _context;
        private readonly Lazy<Task<Dictionary<string, double>>> _frequencyPointsCacheLazy;

        public PerformanceService(AppDbContext context)
        {
            _context = context;
            _frequencyPointsCacheLazy = new Lazy<Task<Dictionary<string, double>>>(async () =>
            {
                return await _context.FrequencyPoints.ToDictionaryAsync(fp => fp.Name, fp => fp.Value);
            });
        }

        public async Task<double> GetCurrentAverageScore(Employee employee)
        {
            var frequencyPoints = await _frequencyPointsCacheLazy.Value;

            // Fetch career track specific weights
            var careerTrackWeights = await _context.CareerTrackCategoryWeights
                .Where(ctw => ctw.CareerTrackName == employee.CareerTrack)
                .ToDictionaryAsync(ctw => ctw.EvaluationCategoryId, ctw => ctw.Weight);

            double weightedSum = 0;
            double totalWeight = 0;

            foreach (var review in employee.PerformanceReviews)
            {             
                foreach (var item in review.ReviewItems)
                {                 
                    if (frequencyPoints.TryGetValue(item.Frequency, out double score))
                    {
                        // Get the weight for this category and career track, default to 1.0 if not found
                        double weight = careerTrackWeights.TryGetValue(item.EvaluationCategoryId, out double w) ? w : 0.25;

                        weightedSum += score * weight;
                        totalWeight += weight;
                    }
                }
            }

            return totalWeight > 0 ? weightedSum / totalWeight : 0;
        }
    }
}
