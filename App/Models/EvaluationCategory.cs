namespace EPAPI.Models
{
    public class EvaluationCategory
    {
        public int Id { get; set; }
        public required string Name { get; set; }  // e.g. Teamwork & Collaboration, Personal Development, etc.
        public ICollection<PerformanceReviewItem> ReviewItems { get; set; } = new List<PerformanceReviewItem>();
    }
}
