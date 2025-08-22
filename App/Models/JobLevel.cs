namespace EPAPI.Models
{
    public class JobLevel
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public double TargetScore { get; set; }
        public int Order { get; set; } // To maintain the order of job levels
    }
}
