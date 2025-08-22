using EPAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EPAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<PerformanceReview> PerformanceReviews { get; set; }
        public DbSet<EvaluationCategory> EvaluationCategories { get; set; }
        public DbSet<PerformanceReviewItem> PerformanceReviewItems { get; set; }
        public DbSet<JobLevel> JobLevels { get; set; }
        public DbSet<FrequencyPoint> FrequencyPoints { get; set; }
        public DbSet<CareerTrackCategoryWeight> CareerTrackCategoryWeights { get; set; } // Added this line
    }
}
