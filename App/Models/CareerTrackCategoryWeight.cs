namespace EPAPI.Models
{
    public class CareerTrackCategoryWeight
    {
        public int Id { get; set; }
        public required string CareerTrackName { get; set; } // e.g., "Technical", "Management"
        public int EvaluationCategoryId { get; set; }
        public EvaluationCategory EvaluationCategory { get; set; } = null!;
        public double Weight { get; set; } // e.g., 1.2 for higher weight, 0.8 for lower
    }
}
