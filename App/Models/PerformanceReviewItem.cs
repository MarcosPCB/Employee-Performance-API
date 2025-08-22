namespace EPAPI.Models
{
    public class PerformanceReviewItem
    {
        public int Id { get; set; }

        public int PerformanceReviewId { get; set; }
        public PerformanceReview PerformanceReview { get; set; } = null!;

        public int EvaluationCategoryId { get; set; }
        public EvaluationCategory EvaluationCategory { get; set; } = null!;

        // Allowed frequency values: Never, Rarely, Frequently, Almost always, Always, Not observed
        public required string Frequency { get; set; } 
    }
}
