using System;
using System.Collections.Generic;

namespace EPAPI.Models
{
    public class PerformanceReview
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;
        public DateTime ReviewDate { get; set; }
        public ICollection<PerformanceReviewItem> ReviewItems { get; set; } = new List<PerformanceReviewItem>();
    }
}
